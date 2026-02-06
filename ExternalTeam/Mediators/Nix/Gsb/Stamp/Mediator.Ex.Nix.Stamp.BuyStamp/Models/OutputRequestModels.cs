using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Stamp.BuyStamp.Models
{
    public class OutputRequest
    {
        [JsonProperty("trackingCode")]
        public long TrackingCode { get; set; }

        [JsonProperty("stampType")]
        public string StampType { get; set; }

        [JsonProperty("requestNationalID")]
        public string RequestNationalId { get; set; }

        [JsonProperty("stampCount")]
        public int StampCount { get; set; }

        [JsonProperty("accessId")]
        public string AccessId { get; set; }

        public static OutputRequest Create(InputRequest request, string accessId, long trackingCode)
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
