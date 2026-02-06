using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شناسه قبض
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BillId { get; set; }

        /// <summary>
        ///شناسه پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentId { get; set; }

        /// <summary>
        ///شماره فاکتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        /// <summary>
        ///مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Amount { get; set; }

        /// <summary>
        ///نوع پرداخت مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MerchantTypePayment { get; set; }

        /// <summary>
        ///بسته های سفارش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string TransactionDate { get; set; }


        /// <summary>
        ///شماره پیگیری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TrackerId { get; set; }

        /// <summary>
        ///شماره مرجع
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReferenceCode { get; set; }

        /// <summary>
        ///شماره ترمینال
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TerminalNumber { get; set; }

        /// <summary>
        ///وضعیت پرداخت قبض (0: موفق و 1: ناموفق)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Status { get; set; }
    }
}
