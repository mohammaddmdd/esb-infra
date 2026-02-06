using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.BuyStamp.Models
{
    public class OutputRequest
    {
        [JsonProperty("trackingCode")]
        public string TrackingCode { get; set; }

        [JsonProperty("stampType")]
        public string StampType { get; set; }

        [JsonProperty("requestNationalID")]
        public string RequestNationalId { get; set; }

        [JsonProperty("stampCount")]
        public int StampCount { get; set; }

        [JsonProperty("accessId")]
        public string AccessId { get; set; }

        public static OutputRequest Create(InputRequest request, string accessId, string trackingCode)
        {
            if (request == null)
                return null;

            return new OutputRequest
            {
                RequestNationalId = request.RequestNationalId,
                StampCount = request.StampCount,
                StampType = request.StampType,
                TrackingCode = trackingCode,
                AccessId = accessId
            };
        }
    }
}
