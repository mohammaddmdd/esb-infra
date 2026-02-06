using Mediator.Ex.Sepah.GetSepahArziAccount.Helpers;
using Mediator.Ex.Sepah.GetSepahArziAccount.Models;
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
using System.Threading.Tasks;

namespace Mediator.Ex.Sepah.GetSepahArziAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.GetExtraValue<string>("REQUEST-" + dispatcherMessage.GetMediatorName());

                var requestItem = string.IsNullOrEmpty(request) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                    request.JsonDeserialize<InputRequest>();

                dispatcherMessage.SecondaryBodyBytes = requestItem.ToJson().ConvertToBytes();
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
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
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
                                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 19);
                                    return;
                                }
                                break;
                            case "2":
                                if (item.CustomerType != personType)
                                {
                                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 19);
                                    return;
                                }
                                break;
                            case "3":
                            case "4":
                                if (item.CustomerType != "3")
                                {
                                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 19);
                                    return;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 12);
                }
                else
                {
                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 4);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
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
