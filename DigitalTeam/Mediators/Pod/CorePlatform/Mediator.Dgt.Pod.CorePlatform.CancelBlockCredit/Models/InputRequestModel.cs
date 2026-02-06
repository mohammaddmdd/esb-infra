using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelBlockCredit.Models
{
    public class InputRequest
    {
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTransactionId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// مبلغ مسدودی
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// نوع در گاه
        /// </summary>
        public string PaymentTerminalType { get; set; }

        /// <summary>
        /// نوع گروه مسدودی
        /// </summary>
        public string GroupType { get; set; }

        public string Wallet { get; set; }

        public string HashCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime InsertDate { get; set; }
    }
}