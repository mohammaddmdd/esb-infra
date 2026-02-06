using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using Mediator.In.Cms.CancelSoldPrepaidCard.Helpers;

namespace Mediator.In.Cms.CancelSoldPrepaidCard.Models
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
                cardPAN = inputRequestModel.CardNumber,
                refundType = inputRequestModel.RefundType,
                depositNumber = inputRequestModel.DepositNumber,
                transactionId = inputRequestModel.TransactionId
            };

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: connectionName,
                    connectionUriString: dispatcherMessage.GetEndPoint(),
                    content: content.ToSafeJson(),
                    writeQueue: "giftcardIn",
                    readQueue: "giftcardOut",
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
                new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "cancelSoldPrepaidCard")
            };
        }
    }
}
