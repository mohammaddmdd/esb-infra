using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.Ach.InquiryCeilingAndFloorAmount.Models;
using Mediator.In.Ach.InquiryCeilingAndFloorAmount.Shared;

namespace Mediator.In.Ach.InquiryCeilingAndFloorAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                   requestId: dispatcherMessage.RequestId,
                   connectionName: dispatcherMessage.ApiOptions[Settings.QueueConnectionName],
                   connectionUriString: dispatcherMessage.GetEndPoint(),
                   content: "",
                   writeQueue: dispatcherMessage.ApiOptions[Settings.WriteQueueName],
                   readQueue: dispatcherMessage.ApiOptions[Settings.ReadQueueName],
                   isAsync: false,
                   requestTimeout: dispatcherMessage.GetRequestTimeout(),
                   consumerListenerIsActive: true,
                   readWriteMode: QueueRequestReadWrite.TextMessage,
                   acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                   username: dispatcherMessage.ApiOptions[Settings.QueueUsername],
                   password: dispatcherMessage.ApiOptions[Settings.QueuePassword],
                   extraData: null,
                   sendNmsReplyTo: true,
                   priority: MsgPriority.VeryHigh);

                dispatcherMessage.QueueRequest.properties = new()
                {
                    new (ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                };

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                dispatcherMessage.EndPointResponse = ResultModel.Create(responseModel);
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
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
