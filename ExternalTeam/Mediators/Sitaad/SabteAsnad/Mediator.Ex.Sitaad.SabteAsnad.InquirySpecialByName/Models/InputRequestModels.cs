using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;


namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByName.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]        
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        [Description("نام")]
        public string Name { get; set; }
    }
}
