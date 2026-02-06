using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.In.Core.RemoveIncapabilityPerson.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string CustomerNumber { get; set; }

        public string NationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string RemoveIncapableDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")] 
        public string RemoverReferenceReporter { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")] 
        public string RemoveMailNumber { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(YYYY/MM/DD)")] 
        public string RemoveMailDate { get; set; }
    }
}

