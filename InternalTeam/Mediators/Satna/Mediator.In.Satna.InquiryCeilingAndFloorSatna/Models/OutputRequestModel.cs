using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Satna.InquiryCeilingAndFloorSatna.Models
{
    public class OutputRequestModel
    {
        public string TransactionKind { get; set; }

        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var content = new OutputRequestModel
            {
                TransactionKind = inputRequestModel.TransactionKind
            };

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
              requestId: dispatcherMessage.RequestId,
              connectionName: "SatnaActivemqConnection", //dispatcherMessage.ApiOptions["ESB-InquiryCeilingAndFloorSatna-QueueConnectionName"],
              connectionUriString: dispatcherMessage.EndPointModel.EndPointUri,
              content: content.ToSafeJson(),
              writeQueue: "InquiryCeilingAndFloorSatnaInput",
              readQueue: "InquiryCeilingAndFloorSatnaOutput",
              isAsync: false,
              requestTimeout: dispatcherMessage.GetRequestTimeout(),
              consumerListenerIsActive: true,
              readWriteMode: QueueRequestReadWrite.TextMessage,
              acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
              username: dispatcherMessage.ApiOptions["ESB-Satna-QueueUsername"],
              password: dispatcherMessage.ApiOptions["ESB-Satna-QueuePassword"],
              extraData: null,
              sendNmsReplyTo: true,
              priority: MsgPriority.VeryHigh);
        }
    }
}