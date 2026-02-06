using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResponseModels
{
    public class ResponseError
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("locationType")]
        public string LocationType { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }
    }
}
