using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.SabteAsnad.InquirySpecialByName.Models
{
    public class InquirySpecialByNameRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("نام")]
        public string Name { get; set; }
    }
}
