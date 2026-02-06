using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models
{
    public class SuccessResponse
    {
        [JsonProperty("master")]
        public ResponseMaster Master { get; set; }

        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("trackingCode")]
        public long? TrackingCode { get; set; }

        [JsonProperty("businessId")]
        public long? BusinessId { get; set; }

        [JsonProperty("businessName")]
        public string BusinessName { get; set; }

        [JsonProperty("isPrimary")]
        public bool? IsPrimary { get; set; }

        [JsonProperty("returnUri")]
        public string ReturnUri { get; set; }

        [JsonProperty("recordVersion")]
        public long? RecordVersion { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("person")]
        public ResponsePerson Person { get; set; }

        [JsonProperty("cheques")]
        public List<ResponseCheque> Cheques { get; set; }

        [JsonProperty("documents")]
        public List<ResponseDocument> Documents { get; set; }

        [JsonProperty("promissories")]
        public List<ResponsePromissory> Promissories { get; set; }
    }
}
