using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models
{
    public class InputRequest
    {
        [Description("شماره/شناسه ملی صادرکننده یا دارنده سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string NationalNumber { get; set; }

        [Description("شناسه کلاینت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }
}
