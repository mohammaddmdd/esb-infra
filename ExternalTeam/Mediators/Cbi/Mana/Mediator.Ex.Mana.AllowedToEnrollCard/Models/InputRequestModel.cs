using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Mana.AllowedToEnrollCard.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [Description("کد پیگیری ارسالی")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:8)=>1114")]
        public string Trace { get; set; }

        [JsonProperty(Required = Required.Always)]
        [Description("نوع شخص")]        
        public int PersonType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:15)=>1114")]
        [Description("کد ملی، شناسه ملی و يا شناسه اتباع بیگانه دارنده شماره کارت")]
        public string Code { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string Iban { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;")]
        public string PanProduct { get; set; }
    }
}
