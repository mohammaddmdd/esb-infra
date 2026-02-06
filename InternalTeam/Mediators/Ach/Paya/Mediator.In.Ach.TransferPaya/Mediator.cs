using Apache.NMS;
using Mediator.In.Ach.TransferPaya.Helper;
using Mediator.In.Ach.TransferPaya.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Ach.TransferPaya
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestTransferPaya = dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.ACH.TRANSFERPAYA");
                var requestItem = requestTransferPaya != null ? requestTransferPaya.JsonDeserialize<InputRequestModel>() : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                CommonHelper.ValidateInputRequest(requestItem);


                var outputRequestModel = OutputRequestModel.CreateRequestModel(requestItem, dispatcherMessage, logger);

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: dispatcherMessage.ApiOptions["ESB-ACH-QueueConnectionName"],
                    connectionUriString: dispatcherMessage.GetEndPoint(),
                    content: outputRequestModel,
                    writeQueue: !string.IsNullOrEmpty(requestItem.AsyncTrackerId)? "CreditTransferInputAsyncTracker" : "CreditTransferInput",
                    readQueue: !string.IsNullOrEmpty(requestItem.AsyncTrackerId) ? "CreditTransferOutputAsyncTracker" : "CreditTransferOutput",
                    isAsync: false,
                    requestTimeout: dispatcherMessage.GetRequestTimeout(),
                    consumerListenerIsActive: true,
                    readWriteMode: QueueRequestReadWrite.TextMessage,
                    acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                    username: dispatcherMessage.ApiOptions["ESB-ACH-QueueUsername"],
                    password: dispatcherMessage.ApiOptions["ESB-ACH-QueuePassword"],
                    extraData: null,
                    sendNmsReplyTo: true,
                   
                    priority: MsgPriority.VeryHigh);

                dispatcherMessage.QueueRequest.properties = new()
                {
                    new (ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                };
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InflowUnHandledExc");
                throw new MediatorException("InflowUnHandledExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<NewPayaResponseModel>();
                dispatcherMessage.EndPointResponse = ResultModel.Set(responseModel);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OutflowUnHandledExc");
                throw new MediatorException("OutflowUnHandledExc", 0);
            }
        }
    }
}

