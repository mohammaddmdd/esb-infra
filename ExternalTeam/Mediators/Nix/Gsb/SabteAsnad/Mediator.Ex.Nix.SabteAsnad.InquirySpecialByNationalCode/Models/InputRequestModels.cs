using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models
{
    public class InputRequest
    {
        [Description("کد ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string NationalCode { get; set; }

        public string Date { get; set; }

        public string Name { get; set; }
    }
}
