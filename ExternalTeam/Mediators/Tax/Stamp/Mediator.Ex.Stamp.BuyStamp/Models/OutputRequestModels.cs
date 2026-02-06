using Newtonsoft.Json;

namespace Mediator.Ex.Stamp.BuyStamp.Models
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

        public static OutputRequest Create(InputRequest inputRequest, string accessId, string trackingCode)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                RequestNationalId = inputRequest.RequestNationalId,
                StampCount = inputRequest.StampCount,
                StampType = inputRequest.StampType,
                TrackingCode = trackingCode,
                AccessId = accessId
            };
        }
    }
}
