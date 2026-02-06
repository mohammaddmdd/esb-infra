using Apache.NMS;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Cms.HotCard.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("cardPAN")]
        public string CardPAN { get; set; }

        [JsonProperty("cause")]
        public int Cause { get; set; }

        [JsonProperty("feePayType")]
        public int FeePayType { get; set; }

        [JsonProperty("clientType")]
        public string ClientType { get; set; }

        [JsonProperty("serviceConsumer")]
        public string ServiceConsumer { get; set; }

        [JsonProperty("payFeeAccountNumber")]
        public string PayFeeAccountNumber { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("deviceIP")]
        public string DeviceIP { get; set; }

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; }

        [JsonProperty("terminalTypeCode")]
        public string TerminalTypeCode { get; set; }

        public static string CreateRequestModelContent(InputRequestModel inputRequest)
        {
            return new OutputRequestModel
            {
                CardPAN = inputRequest.CardNumber,
                Cause = inputRequest.Cause.ToSafeInt(),
                ClientType = inputRequest.ClientType,
                FeePayType = inputRequest.FeePayType.ToSafeInt(),
                PayFeeAccountNumber = inputRequest.PayFeeAccountNumber,
                ServiceConsumer = inputRequest.ServiceConsumer,
                TransactionId = inputRequest.TransactionId,
                DeviceIP = inputRequest.DeviceIP,
                TerminalId = inputRequest.TerminalId,
                TerminalTypeCode = inputRequest.TerminalTypeCode
            }.ToSafeJson();
        }

        public static ExternalQueueRequestModel CreateRequestModelForQueue(DispatcherMessage dispatcherMessage, string content)
        {
            return ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"],
                connectionUriString: dispatcherMessage.GetEndPoint(),
                content: content,
                writeQueue: "hotcardIn",
                readQueue: "hotcardOut",
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"],
                password: dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"],
                extraData: null,
                priority: MsgPriority.VeryHigh,
                sendNmsReplyTo: false);
        }
    }
}
