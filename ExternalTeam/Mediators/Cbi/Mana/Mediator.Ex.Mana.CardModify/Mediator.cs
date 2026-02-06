using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Mana.CardModify.Shares;
using Mediator.Ex.Mana.CardModify.Models;
using Mediator.Ex.Mana.CardModify.Helpers;
using Mediator.Ex.Mana.CardModify.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Mana.CardModify.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
//ESBEX-4070
namespace Mediator.Ex.Mana.CardModify
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var cardInfo = CardInfoOutputRequest.Create(inputRequest.Pan).ToJson().ConvertToBytes();
                var encryptedCardInfo = EncryptionHelper.EncryptAes(cardInfo, dispatcherMessage.ApiOptions[MediatorConst.PublicKeyPem], logger);
                var outputRequest = OutputRequest.Create(inputRequest, encryptedCardInfo);

                dispatcherMessage.EndPointModel.MethodName = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.MethodName);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                CalculateHeaders(dispatcherMessage, requestManager);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                Response response = null;
                Policy<Response>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());
                Result result;
                switch (response)
                {
                    case SuccessResponse successResponse:
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        result = Result.Create(message, successResponse);
                        break;
                    case UnsuccessResponse unsuccessResponse:
                        {
                            if (unsuccessResponse.Status == (int)ManaStatusCodeType.Business)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                                var inputProperties = ExtractInputProperties();
                                var errorItems = (await Task.WhenAll(unsuccessResponse.Result.Select(unsuccessResult => GenerateErrorItem(dispatcherMessage, requestManager, inputProperties, unsuccessResult)))).ToList();
                                result = Result.Create(message, errorItems: errorItems);
                            }
                            else
                            {
                                message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, unsuccessResponse.Status.ToString());
                                result = Result.Create(message, null);
                            }
                            break;
                        }
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                            result = Result.Create(message);
                        }
                        break;
                }
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods   

        private void CalculateHeaders(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var auth = $"{dispatcherMessage.ApiOptions[MediatorConst.Username]}:{dispatcherMessage.ApiOptions[MediatorConst.Password]}";
            var privateKey = dispatcherMessage.ApiOptions[MediatorConst.AcquirerPrivateKey];

            var headersDictionary = new Dictionary<string, string>()
            {
                {MediatorConst.Authorization, $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}" },
                {MediatorConst.Host, dispatcherMessage.ApiOptions[MediatorConst.HostName] },
                {MediatorConst.Accept, MediatorConst.JsonContentType },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
            requestManager.SetHarimSignature(dispatcherMessage, privateKey, null, new[] { MediatorConst.ClientIp, MediatorConst.AcceptVersion, MediatorConst.Authorization, MediatorConst.Accept });
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "accounts" , nameof(InputRequest.Accounts) },
                        { "code" , nameof(InputRequest.Code) },
                        { "encCardInfo.pan" , nameof(InputRequest.Pan) },
                        { "firstName" , nameof(InputRequest.FirstName) },
                        { "iban" , nameof(InputRequest.Iban) },
                        { "lastName" , nameof(InputRequest.LastName) },
                        { "mobileNumber" , nameof(InputRequest.MobileNumber) },
                        { "personType" , nameof(InputRequest.PersonType) },
                        { "state" , nameof(InputRequest.State) },
                        { "trace" , nameof(InputRequest.Trace) },
                     };
        }

        private async Task<ErrorItemWithValue> GenerateErrorItem(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Dictionary<string, string> props, UnsuccessResultResponse error)
        {
            var errorMessage = new Message();
            bool isNahab = false;
            var nahabInvalidCodes = dispatcherMessage.StaticValues[MediatorConst.NahabInvalidCodes].SplitString(",").ToList();
            if (nahabInvalidCodes != null && nahabInvalidCodes.Any() && nahabInvalidCodes.Any(x => string.Equals(x, error.Code, StringComparison.OrdinalIgnoreCase)))
            {
                isNahab = true;
                errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.Nahab, error.Values.FirstOrDefault().ToString());
            }
            else
                errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, error.Code);
            var parameter = !string.IsNullOrWhiteSpace(error.Param) ? (props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param) : null;
            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = parameter,
                ParamPath = parameter,
                Values = error.Values != null && error.Values.Any() && !isNahab ? error.Values : null
            };
        }

        #endregion
    }
}
