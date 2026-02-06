using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.EndorsementRequest.Models
{
    public class InputRequest
    {
        [Description("شماره /شناسه ملی دارنده سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string IssuerNN { get; set; }

        [Description("کد ثنای دارنده سفته")]
        public string IssuerSanaCode { get; set; }

        [Description("شماره همراه دارنده سفته")]
        [JsonProperty(Required = Required.Always)]
        public long IssuerCellphone { get; set; }

        [Description("شماره همراه دارنده سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssuerAccountNumber { get; set; }

        [Description("محل اقامت دارنده سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssuerAddress { get; set; }

        [Description("نوع شخص گیرنده سفته (حقیقی یا حقوقی)")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientType { get; set; }

        [Description("شماره ملی پذیرنده سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string RecipientNN { get; set; }

        [Description("کد ثنای گیرنده سفته")]                
        public string RecipientSanaCode { get; set; }

        [Description("شماره همراه پذیرنده سفته")]
        [JsonProperty(Required = Required.Always)]
        public long RecipientCellphone { get; set; }

        [Description("نام کامل پذیرنده سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientFullName { get; set; }

        [Description("محل پرداخت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RecipientAddress { get; set; }

        [Description("توضیحات")]
        public string Description { get; set; }

        [Description("شناسه یکتای سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PromissoryId { get; set; }

        [Description("شناسه کلاینت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }
}
