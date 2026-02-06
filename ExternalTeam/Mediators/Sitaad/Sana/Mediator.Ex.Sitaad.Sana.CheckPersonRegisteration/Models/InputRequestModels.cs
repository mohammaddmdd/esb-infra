using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string NationalityCode { get; set; }

        [JsonProperty(Required = Required.Always)]        
        public int PersonType { get; set; }              
    }
}
