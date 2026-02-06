using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Stamp.BuyStamp.Models
{
    public class InputRequest
    {                
        [Description("نوع تمبر مورددرخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string StampType { get; set; }

        [Description("شماره ملی/شناسه ملی/شماره اتباع فراگیر خارجی مصرف کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string RequestNationalId { get; set; }

        [Description("تعداد تمبر مورد درخواست")]
        [JsonProperty(Required = Required.Always)]
        public int StampCount { get; set; }
    }
}
