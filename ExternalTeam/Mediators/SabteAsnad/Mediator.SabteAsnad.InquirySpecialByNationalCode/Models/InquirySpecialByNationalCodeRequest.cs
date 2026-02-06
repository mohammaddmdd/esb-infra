using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.SabteAsnad.InquirySpecialByNationalCode.Models
{
    public class InquirySpecialByNationalCodeRequest
    {
        [Description("کد ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalCode { get; set; }
    }
}
