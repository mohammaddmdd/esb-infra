using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.EndorsementRequest.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره/شناسه ملي دارنده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string OwnerNN { get; set; }

        /// <summary>
        /// بررسی اینکه دارنده سفته دارای کد ثنا است یا خیر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool OwnerSanaCheck { get; set; }

        /// <summary>
        /// شماره همراه دارنده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string OwnerCellphone { get; set; }

        /// <summary>
        /// شماره شبا دارنده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerAccountNumber { get; set; }

        /// <summary>
        /// محل اقامت دارنده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerAddress { get; set; }

        /// <summary>
        /// نوع شخص دریافت کننده سفته حقیقی / حقوقی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientType { get; set; }

        /// <summary>
        /// شماره ملی دریافت کننده سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string RecipientNN { get; set; }

        /// <summary>
        /// شماره تلفن دریافت کننده سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string RecipientCellphone { get; set; }

        /// <summary>
        /// نام کامل دریافت کننده سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientFullName { get; set; }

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
