using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Models
{
    public class InputRequest
    {
        /// <summary>
        /// مبلغ چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        /// <summary>
        /// شبای مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationIban { get; set; }

        /// <summary>
        /// شبای مبدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceIban { get; set; }

        /// <summary>
        /// شناسه صیادی چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SayadId { get; set; }

        /// <summary>
        /// اطلاعات اضافی
        /// </summary>
        public string ExtraInfo { get; set; }

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DestinationAccountNumber { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DestinationDocumentItemType { get; set; }


        public string ChequeType { get; set; }
    }
}