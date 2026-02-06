using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetNestedInputs.Models.ResponseModels
{
    internal class ResponseErrorModel
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("locationType")]
        public string LocationType { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
    }
}
