using Mediator.In.Sepah.GetAccountSepah.Models;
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
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Sepah.GetAccountSepah
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.SecondaryBodyBytes = requestModel.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                AddTokenToHeader(dispatcherMessage);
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (responseModel.Result.Any())
                {
                    foreach (var item in responseModel.Result)
                    {
                        var personType = dispatcherMessage.GetExtraValue<string>("PersonType");

                        switch (personType)
                        {
                            case "1":
                                if (item.CustomerType != personType)
                                {
                                    await SetFailedResponse(dispatcherMessage, requestManager, 19);
                                    return;
                                }
                                break;
                            case "2":
                                if (item.CustomerType != personType)
                                {
                                    await SetFailedResponse(dispatcherMessage, requestManager, 19);
                                    return;
                                }
                                break;
                            case "3":
                            case "4":
                                if (item.CustomerType != "3")
                                {
                                    await SetFailedResponse(dispatcherMessage, requestManager, 19);
                                    return;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    await SetFailedResponse(dispatcherMessage, requestManager, 12);
                }
                else
                {
                    await SetFailedResponse(dispatcherMessage, requestManager, 4);
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        private async Task SetFailedResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int errorCode)
        {
            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            var message = await requestManager.GetThirdPartyResultMessages("Ahkam", errorCode.ToString());
            dispatcherMessage.EndPointResponse = ResultModel.Set(errorCode, message.FaMessage);
        }

        private void AddTokenToHeader(DispatcherMessage dispatcherMessage)
        {
            var sepahApiKey = dispatcherMessage.ApiOptions["SepahApiKey"];
            if (!dispatcherMessage.RequestHeaders.ContainsKey("ApiKey"))
                dispatcherMessage.RequestHeaders.Add("ApiKey", new[] { sepahApiKey });
            else
                dispatcherMessage.RequestHeaders["ApiKey"] = new[] { sepahApiKey };
        }
    }
}