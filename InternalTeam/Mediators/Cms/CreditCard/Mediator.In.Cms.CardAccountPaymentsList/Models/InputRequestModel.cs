using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.CardAccountPaymentsList.Models
{
    public class InputRequest
    {

        /// <summary>
        /// شماره پرونده
        /// </summary>
        public long? FileNumber { get; set; }

        /// <summary>
        /// اولین نتیجه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int FirstResult { get; set; }

        /// <summary>
        /// ماکسیمم تعداد نتیجه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }

        /// <summary>
        /// تاريخ پرداخت از
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentDateFrom { get; set; }

        /// <summary>
        /// تاريخ پرداخت تا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentDateTo { get; set; }

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        public string TransactionId { get; set; }

        
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CardPAN { get; set; }

    }
}