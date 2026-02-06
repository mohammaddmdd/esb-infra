using Polly;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sahand.CardChangeState.Enums;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Sahand.CardChangeState.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sahand.CardChangeState.Models.SubModels;
using HeaderHelper = Mediator.Ex.Sahand.CardChangeState.Helpers.HeaderHelper;

//ESBEX-3491
namespace Mediator.Ex.Sahand.CardChangeState
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.SetExtraValue("Trace", inputRequest.Trace);
                var outputRequest = OutputRequest.Set(inputRequest).ToJson();

                dispatcherMessage.EndPointModel.MethodName = "/sahand/rest/v1/card/changeState";
                CreateHeaderRequest(dispatcherMessage, requestManager);
                dispatcherMessage.EndPointModel.MethodName = string.Empty;

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;                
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
                List<ErrorItem> errorItems = null;
                Response response = null;

                Policy<Response>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());

                var trace = dispatcherMessage.GetExtraValue<string>("Trace");

                switch (response)
                {
                    case SuccessResponse sahandSuccessResponse:
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = Result.CreateSuccessResponse(message, sahandSuccessResponse).ToJson();
                        break;
                    case FailedResponse failedResponse:
                        switch (failedResponse.Status)
                        {
                            case Status.Business:
                                {
                                    message = await requestManager.GetResultMessageByRsCode(1651);
                                    var inputProps = ExtractInputProperties();
                                    errorItems = (await Task.WhenAll(failedResponse.Result.Select(c => ConvertToErrorItem(requestManager, inputProps, c)))).ToList();
                                    dispatcherMessage.EndPointResponse = Result.CreateFailedResponse(message, trace, errorItems).ToJson();
                                    break;
                                }
                            case Status.Authentication:
                            case Status.Authorization:
                            case Status.Timeout:
                            case Status.InternalServerError:
                            default:
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("CbiSahand", failedResponse.Result[0].Code);
                                dispatcherMessage.EndPointResponse = Result.CreateFailedResponse(message, trace, errorItems).ToJson();
                                break;
                        }
                        break;
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode(1651);
                            dispatcherMessage.EndPointResponse = Result.CreateFailedResponse(message, trace, errorItems).ToJson();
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

        private static void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var headerKeyValues = new Dictionary<string, string>
            {
                {"Authorization", CreateBasicAuth(dispatcherMessage)},
                {"accept", "application/json" },
                {"content-type", "application/json" },
            };

            HeaderHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);

            var privateKey = dispatcherMessage.ApiOptions["SahandAcquirerPrivateKey"];
            requestManager.SetHarimSignature(dispatcherMessage, privateKey, null, new[] { "ClientIP", "Accept-Version", "Authorization", "host", "Signature" });
        }

        private static string CreateBasicAuth(DispatcherMessage dispatcherMessage)
        {
            var sahandSharedSecret = dispatcherMessage.ApiOptions["SahandSharedSecret"];
            var sahandUserName = dispatcherMessage.ApiOptions["SahandUserName"];

            return HeaderHelper.GenerateBasicAuth(sahandSharedSecret, sahandUserName);
        }

        private async Task<ErrorItem> ConvertToErrorItem(IRequestManager requestManager, Dictionary<string, string> props, SahandFailedResponseResult error)
        {
            var errorMessage = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("CbiSahand", error.Code);

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = error.Description,
                ParamName = error.Param,
                ParamPath = props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param,
                Values = error.Values
            };
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "iranianPaymentAccountReference" , "IranianPAR" },
                        { "status" , "Status" },
                     };
        }

        #endregion
    }
}
