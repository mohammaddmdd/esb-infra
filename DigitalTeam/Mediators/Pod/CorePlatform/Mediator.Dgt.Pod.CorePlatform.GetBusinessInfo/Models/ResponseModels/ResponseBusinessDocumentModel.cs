using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels
{
    public class ResponseBusinessDocument
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("registrar")]
        public ResponseRequester Registrar { get; set; }

        [JsonProperty("registrationDate")]
        public long? RegistrationDate { get; set; }

        [JsonProperty("deleted")]
        public bool? Deleted { get; set; }
    }
}
