using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.VezaratKar.DecileRankV2.Models
{
    public class InputRequest
    {        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string NationalCode { get; set; }        
        
    }
}