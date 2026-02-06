using Apache.NMS;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace Mediator.In.Cms.ChargeGiftCard.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("cardPAN")]
        public string CardNumber { get; set; }
        [JsonProperty("amount")]
        public double Amount { get; set; }
        [JsonProperty("srcAccountNumber")]
        public string DepositNumber { get; set; }
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"];
            var password = dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"];
            var connectionName = dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"];
            var content = new OutputRequestModel
            {
                CardNumber = inputRequestModel.CardNumber,
                Amount = inputRequestModel.Amount.ToSafeDouble(),
                DepositNumber = inputRequestModel.DepositNumber,
                TransactionId = inputRequestModel.TransactionId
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
                new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "chargeGiftCard")
            };
        }
    }
}
