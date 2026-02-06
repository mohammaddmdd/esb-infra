using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SaftehV3Hovita.GuaranteeRequest.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نوع شخص ضامن سفته (حقيقني يا حقوقی)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GuaranteeType { get; set; }

        /// <summary>
        /// شماره/ شناسه ملي ضامن سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string GuaranteeNN { get; set; }

        /// <summary>
        ///  فلگ بررسی اينکه ضامن دارای کد ثنا هست یا نه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool GuaranteeSanaCheck { get; set; }

        /// <summary>
        /// شماره تلفن ضامن سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string GuaranteeCellphone { get; set; }

        /// <summary>
        /// شماره شبا ضامن سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GuaranteeAccountNumber { get; set; }

        /// <summary>
        /// نام کامل ضامن سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GuaranteeFullName { get; set; }

        /// <summary>
        /// محل اقامت ضامن سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GuaranteeAddress { get; set; }

        /// <summary>
        /// شماره/شناسه ملی صادرکننده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string NationalNumber { get; set; }


        /// <summary>
        /// محل پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentPlace { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// شناسه یکتای سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PromissoryId { get; set; }

        /// <summary>
        /// مشخصات کاربر فراخوانی کننده 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

    }
}
