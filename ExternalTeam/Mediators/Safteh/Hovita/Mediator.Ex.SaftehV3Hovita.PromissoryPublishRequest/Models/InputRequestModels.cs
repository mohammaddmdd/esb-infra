using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishRequest.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نوع شخص صادرکننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssuerType { get; set; }

        /// <summary>
        /// شماره/ شناسه ملي صادرکننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string IssuerNN { get; set; }

        /// <summary>
        /// دارا بودن کد ثنا 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool IssuerSanaCheck { get; set; }

        /// <summary>
        /// شماره همراه صادرکننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string IssuerCellphone { get; set; }

        /// <summary>
        /// نام کامل صادرکننده سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssuerFullName { get; set; }

        /// <summary>
        /// شماره شباي صادرکننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssuerAccountNumber { get; set; }

        /// <summary>
        /// محل اقامت صادرکننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssuerAddress { get; set; }

        /// <summary>
        /// كد پستي صادرکننده سفته
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(10:10)=>1114;NumericString=>1194")]
        public string IssuerPostalCode { get; set; }

        /// <summary>
        /// نوع شخص دريافت کننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientType { get; set; }

        /// <summary>
        /// شماره ملي دريافت کننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string RecipientNN { get; set; }

        /// <summary>
        /// شماره همراه دريافت کننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string RecipientCellphone { get; set; }

        /// <summary>
        /// نام کامل دريافت کننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientFullName { get; set; }

        /// <summary>
        /// محل پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PaymentPlace { get; set; }

        /// <summary>
        /// مبلغ تعهد (ريال)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        /// <summary>
        /// تار يخ سررسيد
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string DueDate { get; set; }

        /// <summary>
        /// توضيحات
        /// </summary>        
        public string Description { get; set; }

        /// <summary>
        /// اطلاعات كارگرار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

        /// <summary>
        /// قابل حواله كرد بودن سفته 
        /// </summary>
        public bool? Transferable { get; set; }
    }
}
