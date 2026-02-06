using Mediator.In.ModernBanking.TransactionCeiling.Models;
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
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.TransactionCeiling
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var modernBankingToken = dispatcherMessage.GetExtraValue<string>("ModernBankingToken");
                if (string.IsNullOrEmpty(modernBankingToken))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.ModernBanking.GetToken");
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    {
                        dispatcherMessage.RequestHeaders.Add("Authorization", new[] { modernBankingToken });
                    }
                    else
                    {
                        dispatcherMessage.RequestHeaders["Authorization"] = new[] { modernBankingToken };
                    }
                    dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(inputRequestModel);
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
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
                            var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            if (responseModel == null || !responseModel.Any())
                            {
                                message = await requestManager.GetResultMessageByRsCode(1122);
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);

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
                            var errorModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorModel>();
                            logger.LogDebug($"Error Response Body: {errorModel.ToJson()}");
                            var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", errorModel?.Code);
                            if (!string.IsNullOrEmpty(errorModel?.Message))
                            {
                                message.FaMessage = errorModel.Message;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                            break;
                        }
                    default:
                        throw new MediatorException("UnHandledResponse", 0);
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}