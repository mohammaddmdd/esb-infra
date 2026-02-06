using Apache.NMS;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace Mediator.In.Cms.CloseCardAccount.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("fileNumber")]
        public string FileNumber { get; set; }

        [JsonProperty("cardPAN")]
        public string CardNumber { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("clientType")]
        public string ClientType { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        private static OutputRequestModel Map(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel
            {
                FileNumber = inputRequestModel.FileNumber,
                CardNumber = inputRequestModel.CardNumber,
                BranchCode = inputRequestModel.BranchCode,
                CustomerNumber = inputRequestModel.CustomerNumber,
                ClientType = inputRequestModel.ClientType,
                TransactionId = inputRequestModel.TransactionId
            };
        }

        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var outputRequestModel = Map(inputRequestModel);
            var content = outputRequestModel.ToSafeJson();

            var requestId = dispatcherMessage.RequestId;
            var connectionName = dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"];
            var connectionUriString = dispatcherMessage.GetEndPoint();
            var writeQueue = "cardaccountcreationIn";
            var readQueue = "cardaccountcreationOut";
            var requestTimeout = dispatcherMessage.GetRequestTimeout();
            var readWriteMode = QueueRequestReadWrite.TextMessage;
            var acknowledgementMode = AcknowledgementMode.ClientAcknowledge;
            var username = dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"];
            var password = dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"];
            var priority = MsgPriority.VeryHigh;

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                requestId,
                connectionName,
                connectionUriString,
                content,
                writeQueue,
                readQueue,
                isAsync: false,
                requestTimeout,
                consumerListenerIsActive: true,
                readWriteMode,
                acknowledgementMode,
                username,
                password,
                extraData: null,
                priority,
                sendNmsReplyTo: false);

            dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>
            {
                new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method","closeCardAccount")
            };

            dispatcherMessage.ContentType = "application/json";
        }
    }
}
