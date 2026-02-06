using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.CreateCollateral.Models
{
    public class ResponseModel
    {
        [JsonProperty(PropertyName = "trackingCode")]
        public string TrackingCode { get; set; }

        [JsonProperty(PropertyName = "uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty(PropertyName = "link")]
        public string Link { get; set; }
    }
}
