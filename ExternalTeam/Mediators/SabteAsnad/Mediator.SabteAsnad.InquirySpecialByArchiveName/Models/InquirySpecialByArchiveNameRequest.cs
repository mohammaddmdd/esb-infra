using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.SabteAsnad.InquirySpecialByArchiveName.Models
{
    public class InquirySpecialByArchiveNameRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("نام")]
        public string Name { get; set; }
    }
}
