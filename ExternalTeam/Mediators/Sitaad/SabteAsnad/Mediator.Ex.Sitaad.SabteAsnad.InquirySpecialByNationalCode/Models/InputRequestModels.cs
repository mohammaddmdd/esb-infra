using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByNationalCode.Models
{
    public class InputRequest
    {
        [Description("کد ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string NationalCode { get; set; }

    }
}
