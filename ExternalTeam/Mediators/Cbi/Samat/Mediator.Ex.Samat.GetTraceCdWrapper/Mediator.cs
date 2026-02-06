using Apache.NMS;
using Mediator.Ex.Samat.GetTraceCdWrapper.Helpers;
using Mediator.Ex.Samat.GetTraceCdWrapper.Models;
using Mediator.Ex.Samat.GetTraceCdWrapper.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Samat.GetTraceCdWrapper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (string.IsNullOrEmpty(requestModel.TransactionId))
                    throw new MediatorException("invalidInput", 1038);

                var (Success, rsCode) = await requestManager.CheckTransactionIdFormat(requestModel.TransactionId, dispatcherMessage.Client);
                if (!Success)
                {
                    throw new MediatorException("InvalidTrx", rsCode);
                }

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString();
                var outputRequest = OutputRequest.Create(inputRequest, "tracenumberrequest");
                string readQueue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.EsbReadQueue);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: "SamatActiveMq",
                connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
                content: outputRequest.ToSafeJson(),
                writeQueue: CommonHelper.GetConfig(dispatcherMessage, MediatorConst.EsbWriteQueue),
                readQueue: readQueue,
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: false,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: CommonHelper.GetConfig(dispatcherMessage, MediatorConst.QueueUsername),
                password: CommonHelper.GetConfig(dispatcherMessage, MediatorConst.QueuePassword)
                );

                dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>()
                {
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId),
                    new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "ReplyQueueName", readQueue)
                };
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
                var endpoint = dispatcherMessage.EndPointResponse.ToSafeString();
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
    }
}
