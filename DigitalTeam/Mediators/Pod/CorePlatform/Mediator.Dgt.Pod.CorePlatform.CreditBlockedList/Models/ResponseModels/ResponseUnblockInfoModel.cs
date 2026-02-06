using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels
{
    public class ResponseUnBlockInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("issuer")]
        public ResponseIssuer Issuer { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }
    }
}
