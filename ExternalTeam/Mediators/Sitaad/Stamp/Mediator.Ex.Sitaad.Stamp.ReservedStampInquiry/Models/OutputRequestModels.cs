using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.ReservedStampInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("trackingCode")]
        public string TrackingCode { get; set; }

        [JsonProperty("requestNationalID")]
        public string NationalId { get; set; }

        [JsonProperty("accessId")]
        public string AccessId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string accessId)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                TrackingCode = inputRequest.TrackingCode,
                NationalId = inputRequest.NationalId,
                AccessId = accessId
            };
        }
    }
}
