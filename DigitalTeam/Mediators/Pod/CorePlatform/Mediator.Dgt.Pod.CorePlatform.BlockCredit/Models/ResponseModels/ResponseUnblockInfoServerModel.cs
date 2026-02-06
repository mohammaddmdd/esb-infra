using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResponseModels
{
    public class ResponseUnblockInfoServer
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("issuer")]
        public ResponseUserServer Issuer { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("unblockInfoLetterServer")]
        public ResponseLetterServer UnblockInfoLetterServer { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("amount")]
        public Decimal? Amount { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

    }
}
