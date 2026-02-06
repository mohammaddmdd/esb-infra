using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [JsonProperty("enClientName")]
        public string EnClientName { get; set; }
    }
}
