using Apache.NMS;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Cms.IssueAndSellGiftCard.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("cardGroupCode")]
        public string CardGroupCode { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("fileDesc")]
        public string FileDesc { get; set; }

        [JsonProperty("textOnGiftCard")]
        public string TextOnGiftCard { get; set; }

        [JsonProperty("payType")]
        public string PayType { get; set; }

        [JsonProperty("feePayType")]
        public string FeePayType { get; set; }

        [JsonProperty("payAccountNumber")]
        public string PayAccountNumber { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("publicKey")]
        public string PublicKey { get; set; }

        [JsonProperty("isReal")]
        public bool? IsReal { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("cardBuyerFirstName")]
        public string CardBuyerFirstName { get; set; }

        [JsonProperty("cardBuyerLastName")]
        public string CardBuyerLastName { get; set; }

        [JsonProperty("docNumber")]
        public string DocNumber { get; set; }

        [JsonProperty("nationalId")]
        public string NationalId { get; set; }

        [JsonProperty("deviceIP")]
        public string DeviceIP { get; set; }

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; }

        [JsonProperty("terminalTypeCode")]
        public string TerminalTypeCode { get; set; }

        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string publicKey)
        {
            var username = dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"];
            var password = dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"];
            var connectionName = dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"];
            var content = new OutputRequestModel
            {
                CardGroupCode = inputRequestModel.CardGroupCode,
                Amount = inputRequestModel.Amount,
                FileDesc = inputRequestModel.FileDesc,
                TextOnGiftCard = inputRequestModel.TextOnGiftCard,
                PayType = inputRequestModel.PayType,
                FeePayType = inputRequestModel.FeePayType,
                PayAccountNumber = inputRequestModel.PayAccountNumber,
                TransactionId = inputRequestModel.TransactionId,
                PublicKey = publicKey,
                IsReal = inputRequestModel.IsReal,
                CustomerNumber = inputRequestModel.CustomerNumber,
                CardBuyerFirstName = inputRequestModel.CardBuyerFirstName,
                CardBuyerLastName = inputRequestModel.CardBuyerLastName,
                DocNumber = inputRequestModel.BirthCertificateNumber,
                NationalId = inputRequestModel.NationalId,
                DeviceIP = inputRequestModel.DeviceIP,
                TerminalId = inputRequestModel.TerminalId,
                TerminalTypeCode = inputRequestModel.TerminalTypeCode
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
                new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "issueAndSellGiftCard")
            };
        }
    }
}