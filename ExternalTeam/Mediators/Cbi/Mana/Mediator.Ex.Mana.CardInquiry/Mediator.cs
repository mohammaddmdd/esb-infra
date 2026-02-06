using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Mana.CardInquiry.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Mana.CardInquiry.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Mana.CardInquiry.Helpers.HeaderHelper;
using Mediator.Ex.Mana.CardInquiry.Helpers;

namespace Mediator.Ex.Mana.CardInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();              

                var encryptedCardInfo = EncryptionHelper.EncryptAes(CardInfoOutputRequest.Set(inputRequest.Pan).ToJson().ConvertToBytes(), dispatcherMessage.ApiOptions["Ex-Mana-AcquirerPublicKeyPem"], logger);

                var outputRequest = OutputRequest.Set(inputRequest, encryptedCardInfo);

                dispatcherMessage.EndPointModel.MethodName = CommonHelper.GetConfig(dispatcherMessage, "Ex-Mana-MethodName");
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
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
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                List<ErrorItemWithValue> errorItems = null;
                Response response = null;
                Policy<Response>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());

                switch (response)
                {
                    case SuccessResponse successResponse:
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = Result.Set(message, successResponse).ToJson();
                        break;
                    case FailedResponse failedResponse:
                        switch (failedResponse.Status)
                        {
                            case 400:
                                {
                                    message = await requestManager.GetResultMessageByRsCode(0);
                                    var inputProps = ExtractInputProperties();
                                    errorItems = (await Task.WhenAll(failedResponse.FailedResult.Select(e => ConvertToErrorItem(requestManager, dispatcherMessage, inputProps, e)))).ToList();
                                    dispatcherMessage.EndPointResponse = Result.Set(message, errorItems: errorItems).ToJson();
                                    break;
                                }

                            default:
                                message = await requestManager.GetThirdPartyResultMessages("CbiMana", failedResponse.Status.ToString());
                                dispatcherMessage.EndPointResponse = Result.Set(message, errorItems: errorItems).ToJson();
                                break;
                        }
                        break;
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode(0);
                            dispatcherMessage.EndPointResponse = Result.Set(message).ToJson();
                        }
                        break;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var headerKeyValues = new Dictionary<string, string>
            {
                {"Authorization", CreateBasicAuth(dispatcherMessage)},
                {"host", dispatcherMessage.ApiOptions["Ex-Mana-HostName"]},
                {"Accept", "application/json" }
            };

            HeaderHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);

            var manaPrivateKey = dispatcherMessage.ApiOptions["Ex-Mana-AcquirerPrivateKey"];
            requestManager.SetHarimSignature(dispatcherMessage, manaPrivateKey, null, new[] { "ClientIP", "Accept-Version", "Authorization", "Accept" });
        }

        private string CreateBasicAuth(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["Ex-Mana-Username"]}:{dispatcherMessage.ApiOptions["Ex-Mana-Password"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
            return authBasic;
        }

        private async Task<ErrorItemWithValue> ConvertToErrorItem(IRequestManager requestManager, DispatcherMessage dispatcherMessage, Dictionary<string, string> props, Error error)
        {
            Message errorMessage = new Message();
            var isNahab = false;
            var nahabInvalidCodes = dispatcherMessage.StaticValues["Ex-CardInquiry-NahabInvalidCodes"].SplitString(",").ToList();
            if (nahabInvalidCodes != null && nahabInvalidCodes.Any() && nahabInvalidCodes.Any(x => string.Equals(x, error.Code, StringComparison.OrdinalIgnoreCase)))
            {
                isNahab = true;
                errorMessage = await requestManager.GetThirdPartyResultMessages("CbiNahab", error.Values.FirstOrDefault().ToString());
            }
            else
                errorMessage = await requestManager.GetThirdPartyResultMessages("CbiMana", error.Code);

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
                        { "encCardInfo.pan" , "Pan" }
                     };
        }

        #endregion
    }
}