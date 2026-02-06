using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.In.Cms.GetCustomerNumberByCard.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Cms.GetCustomerNumberByCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.SetExtraValue("Mobile", inputRequestModel.Mobile);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                Message message;
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResultModel>();
                if (responseModel.RsCode == 1)
                {
                    var mobile = dispatcherMessage.GetExtraValue<string>("Mobile");
                    if (mobile == responseModel.ResultData.Mobile)
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(2816);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
