using Mediator.In.Cms.HotCard.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Cms.HotCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var outputRequestModel =  OutputRequestModel.CreateRequestModelContent(inputRequestModel);
                dispatcherMessage.QueueRequest = OutputRequestModel.CreateRequestModelForQueue(dispatcherMessage, outputRequestModel);
                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                    {
                        new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "hotCard")
                    };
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
                var responseModel = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                if (responseModel == null)
                    throw new MediatorException("ResponseModelIsNull", 0);

                var message = await requestManager.GetResultMessageByRsCode(0);

                if (responseModel.ServiceRsCode == 1)
                     message = await requestManager.GetResultMessageByRsCode(1);
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages("CMS", responseModel.ServiceRsCode.ToSafeString());
                    message.FaMessage = string.IsNullOrEmpty(responseModel.Message) ? message.FaMessage : responseModel.Message;

                }
                dispatcherMessage.EndPointResponse = ResultModel.Create(message);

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
