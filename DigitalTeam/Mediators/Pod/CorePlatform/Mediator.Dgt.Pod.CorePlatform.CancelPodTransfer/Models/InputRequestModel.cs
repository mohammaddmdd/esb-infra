using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه یکتای انتقال وجه
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }//UniqueId 

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTransactionId { get; set; }

        public string SrcUserId { get; set; }

        public decimal? Amount { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public string Description { get; set; }

        public int? ToolCodeType { get; set; }

        public string SrcDepositNumber { get; set; }

        public string SrcToolCode { get; set; }

        public string SrcToolId { get; set; }

        public string DetailType { get; set; }

        public string PaymentId { get; set; }

        public DateTime? InsertDate { get; set; }

        public TransactionKind TransactionType { get; set; }
    }
}
