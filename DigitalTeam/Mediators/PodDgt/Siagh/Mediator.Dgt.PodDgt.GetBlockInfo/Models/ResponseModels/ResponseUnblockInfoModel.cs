using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels
{
    public class ResponseUnblockInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("issuer")]
        public ReponseIssuer Issuer { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("unblockInfoLetterSrv")]
        public ResponseUnblockInfoLetterSrv UnblockInfoLetterSrv { get; set; }
    }
}
