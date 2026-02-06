using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models
{
    public class OutputRequest
    {

        [JsonProperty("businessId")]
        public int? BusinessId { get; set; }

        [JsonProperty("trackingCode")]
        public long TrackingCode { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                BusinessId = data.BusinessId,
                TrackingCode = data.TrackingCode
            };
        }
    }
}
