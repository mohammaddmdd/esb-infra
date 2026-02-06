using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("شماره موبایل تله کیش")]
        public string Mobile { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("نوع مانده بدهی")]
        public string Type { get; set; }
    }
}
