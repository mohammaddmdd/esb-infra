using System;
using Polly;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Mana.CardEnrollment.Models;
using Mediator.Ex.Mana.CardEnrollment.Models.SubModels;
using Mediator.Ex.Mana.CardEnrollment.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Mana.CardEnrollment.Helpers.HeaderHelper;
using Mediator.Ex.Mana.CardEnrollment.Helpers;
//ESBEX-4070
namespace Mediator.Ex.Mana.CardEnrollment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var encriptedCardInfo = EncryptionHelper.EncryptAes(EncCardInfo.Set(inputRequest.Pan).ToJson().ConvertToBytes(), dispatcherMessage.ApiOptions[ManaConsts.AcquirerPublicKey], logger);

                var outputRequest = OutputRequest.Create(inputRequest, encriptedCardInfo);

                dispatcherMessage.EndPointModel.MethodName = CommonHelper.GetConfig(dispatcherMessage, ManaConsts.MethodName);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = ManaConsts.ContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CreateHeaderRequest(dispatcherMessage, requestManager);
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ManaResponseIsNull", (int)RsCodeType.UnknownError);

                List<ErrorItemWithValue> errorItems = null;
                string endPointResponse;
                Response response = null;
                Message message;

                Policy<Response>
                .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());

                switch (response)
                {
                    case SuccessResponse successResponse:
                        {
                            if (successResponse?.Status == null)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                            else if (successResponse.Status == (int)ManaRsCodeType.SuccessResult)
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            else
                                message = await requestManager.GetThirdPartyResultMessages(ManaConsts.SourceNameMana, successResponse.Status.ToString());

                            endPointResponse = Result.Set(message, successResponse).ToJson();
                            break;
                        }
                    case FailedResponse failedResponse:
                        {
                            switch (failedResponse.Status)
                            {
                                case 400:
                                    {
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                                        var inputProps = ExtractInputProperties();
                                        errorItems = (await Task.WhenAll(failedResponse.Result.Select(e => ConvertToErrorItem(requestManager, dispatcherMessage, inputProps, e)))).ToList();
                                        endPointResponse = Result.Set(message, errorItems: errorItems).ToJson();
                                        break;
                                    }

                                default:
                                    message = await requestManager.GetThirdPartyResultMessages(ManaConsts.SourceNameMana, failedResponse.Status.ToString());
                                    endPointResponse = Result.Set(message, errorItems: errorItems).ToJson();
                                    break;
                            }
                            break;
                        }
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                            endPointResponse = Result.Set(message).ToJson();
                            break;
                        }
                }

                dispatcherMessage.EndPointResponse = endPointResponse;
                dispatcherMessage.ContentType = ManaConsts.ContentType;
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

        private void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var headerKeyValues = new Dictionary<string, string>
            {
                {ManaConsts.Authorization, CreateBasicAuth(dispatcherMessage)},
                {ManaConsts.Host, dispatcherMessage.ApiOptions[ManaConsts.HostName]},
                {ManaConsts.Accept, ManaConsts.ContentType }
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headerKeyValues);

            var manaPrivateKey = dispatcherMessage.ApiOptions[ManaConsts.AcquirerPrivateKey];
            requestManager.SetHarimSignature(dispatcherMessage, manaPrivateKey, null, new[] { ManaConsts.ClientIP, ManaConsts.AcceptVersion, ManaConsts.Authorization, ManaConsts.Accept });
        }

        private string CreateBasicAuth(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions[ManaConsts.Username]}:{dispatcherMessage.ApiOptions[ManaConsts.Password]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
            return authBasic;
        }

        private async Task<ErrorItemWithValue> ConvertToErrorItem(IRequestManager requestManager, DispatcherMessage dispatcherMessage, Dictionary<string, string> props, FailedResponseResult error)
        {
            Message errorMessage = new Message();
            var isNahab = false;
            var nahabInvalidCodes = dispatcherMessage.StaticValues[ManaConsts.NahabInvalidCodes].SplitString(",").ToList();
            if (nahabInvalidCodes != null && nahabInvalidCodes.Any() && nahabInvalidCodes.Any(x => string.Equals(x, error.Code, StringComparison.OrdinalIgnoreCase)))
            {
                isNahab = true;
                errorMessage = await requestManager.GetThirdPartyResultMessages(ManaConsts.SourceNameNahab, error.Values.FirstOrDefault().ToString());
            }
            else
                errorMessage = await requestManager.GetThirdPartyResultMessages(ManaConsts.SourceNameMana, error.Code);

            var param = !string.IsNullOrWhiteSpace(error.Param) ? (props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param) : null;

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = param,
                ParamPath = param,
                Values = error.Values != null && error.Values.Any() && !isNahab ? error.Values : null
            };
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "encCardInfo.pan" , "Pan" },
                        { "firstName" , "FirstName" },
                        { "lastName" , "LastName" },
                        { "personType" , "PersonType" },
                        { "code" , "Code" },
                        { "mobileNumber" , "MobileNumber" },
                        { "iban" , "Iban" },
                        { "accounts" , "Accounts" },
                     };
        }

        #endregion
    }
}
