using Apache.NMS;
using Mediator.In.Cms.IssueVirtualCard.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Cms.IssueVirtualCard.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("isReal")]
        public bool IsReal { get; set; }
        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }
        [JsonProperty("cardGroupCode")]
        public string CardGroupCode { get; set; }
        [JsonProperty("feePayType")]
        public string FeePayType { get; set; }
        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }
        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("cardHolderFullName")]
        public string CardHolderFullName { get; set; }
        [JsonProperty("deviceIP")]
        public string DeviceIP { get; set; }
        [JsonProperty("terminalId")]
        public string TerminalId { get; set; }
        [JsonProperty("terminalTypeCode")]
        public string TerminalTypeCode { get; set; }
        public static OutputRequestModel CreateRequestModelContent(InputRequestModel inputRequest)
        {
            return new OutputRequestModel
            {
                IsReal = inputRequest.IsReal,
                CustomerNumber = inputRequest.CustomerNumber,
                CardGroupCode = inputRequest.CardGroupCode,
                FeePayType = inputRequest.FeePayType,
                DepositNumber = inputRequest.DepositNumber,
                BranchCode = inputRequest.BranchCode,
                CardHolderFullName = inputRequest.CardHolderFullName,
                TransactionId = inputRequest.TransactionId,
                DeviceIP = inputRequest.DeviceIP,
                TerminalId = inputRequest.TerminalId,
                TerminalTypeCode = inputRequest.TerminalTypeCode
            };
        }
        public static ExternalQueueRequestModel CreateRequestModelForQueue(DispatcherMessage dispatcherMessage, OutputRequestModel content)
        {
            return ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions[Consts.ConnectionName],
                connectionUriString: dispatcherMessage.GetEndPoint(),
                content: content.ToSafeJson(),
                writeQueue: Consts.WriteQueue,
                readQueue: Consts.ReadQueue,
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: dispatcherMessage.ApiOptions[Consts.UserName],
                password: dispatcherMessage.ApiOptions[Consts.Password],
                extraData: null,
                priority: MsgPriority.VeryHigh,
                sendNmsReplyTo: false);
        }
    }
}
