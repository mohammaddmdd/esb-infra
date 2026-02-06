using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByName.Models
{
    public class InputRequest
    {
        [Description("نام")]
        [JsonProperty(Required = Required.Always)]        
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string Name { get; set; }

        public string NationalCode { get; set; }

        public string Date { get; set; }
    }
}
