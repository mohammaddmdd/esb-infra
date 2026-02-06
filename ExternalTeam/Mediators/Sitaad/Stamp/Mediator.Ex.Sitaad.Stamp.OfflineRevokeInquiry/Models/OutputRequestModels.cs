using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevokeInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestNationalID")]
        public string NationalId { get; set; }

        [JsonProperty("usedTrackingCode")]
        public string UsedTrackingCode { get; set; }

        [JsonProperty("accessId")]
        public string AccessId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string accessId)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(accessId))
                return null;

            return new OutputRequest
            {
                NationalId = inputRequest.NationalId,
                UsedTrackingCode = inputRequest.UsedTrackingCode,
                AccessId = accessId
            };
        }
    }
}
