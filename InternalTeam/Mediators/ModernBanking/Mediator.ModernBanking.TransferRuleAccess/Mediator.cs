using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.ModernBanking.TransferRuleAccess
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var modernBankingToken = dispatcherMessage.GetExtraValue<string>("ModernBankingToken");

                if (string.IsNullOrEmpty(modernBankingToken))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.ModernBanking.GetToken");
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                        dispatcherMessage.RequestHeaders.Add("Authorization", new[] { modernBankingToken });
                    else
                        dispatcherMessage.RequestHeaders["Authorization"] = new[] { modernBankingToken };

                    dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                    {
                        {"input.userAccessId", requestModel.UserAccessId.ToString()}
                    };
                }

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:
                        {
                            var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Response>>();
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = new
                            {
                                IsSuccess = true,
                                message.RsCode,
                                Message = message.FaMessage,
                                ResultData = responseModel
                            }.ToJson();
                            break;
                        }
                    case HttpStatusCode.Unauthorized:
                        await cacheService.DeleteKey("ModernBankingToken");
                        logger.MediatorOutFlowData(dispatcherMessage.EndPointResponse);
                        dispatcherMessage.MediatorIndex--;
                        return;
                    case HttpStatusCode.BadRequest:
                    case HttpStatusCode.InternalServerError:
                        {
                            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorModel>();
                            var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.Code);
                            dispatcherMessage.EndPointResponse = SetErrorResult(message.RsCode, response.Message);
                            break;
                        }
                    default:
                        throw new MediatorException("UnHandledResponse", 0);
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }

            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetErrorResult(int rsCode, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = errorMessage
            }.ToJson();
        }
    }
}
