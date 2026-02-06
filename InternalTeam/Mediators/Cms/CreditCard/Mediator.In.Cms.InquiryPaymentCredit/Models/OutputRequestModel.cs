using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace Mediator.In.Cms.InquiryPaymentCredit.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"];
            var password = dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"];
            var connectionName = dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"];
            var content = new
            {
                referenceNumber = inputRequestModel.ReferenceNumber
            };

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: connectionName,
                connectionUriString: dispatcherMessage.GetEndPoint(),
                content: content.ToSafeJson(),
                writeQueue: "paymentIn",
                readQueue: "paymentOut",
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: username,
                password: password,
                extraData: null,
                priority: MsgPriority.VeryHigh,
                sendNmsReplyTo: false);

            dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>
            {
                new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "inquiryPayment")
            };
        }
    }
}
