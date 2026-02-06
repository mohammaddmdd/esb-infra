using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.PublishPaymentNumber.Models
{
    public class InputRequest
    {
        [Description("نوع شخص برات کش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssuerType { get; set; }

        [Description("شماره/ شناسه ملی برات کش ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string IssuerNationalNumber { get; set; }

        [Description("فلگ بررسی اینکه صادرکننده دارای کد ثنا هست یا خیر")]
        [JsonProperty(Required = Required.Always)]        
        public bool IssuerSanaCheck { get; set; }

        [Description("نوع شخص برات گیر )حقیقی یا حقوقی(")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientType { get; set; }

        [Description("شماره ملی برات گیر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string RecipientNationalNumber { get; set; }

        [Description("نوع شخص دارنده برات )حقیقی یا حقوقی(")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OwnerType { get; set; }

        [Description("شماره/ شناسه ملی دارنده برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string OwnerNationalNumber { get; set; }

        [Description("مبلغ تعهد )ریال( ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Amount { get; set; }

        [Description("رشته 16 رقمی کد سپام برات برای صدور برات زنجیره تامین ")]        
        public string SepamCode { get; set; }
        
        [Description("رشته ی شامل اطلاعات کارگزار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }        
    }
}
