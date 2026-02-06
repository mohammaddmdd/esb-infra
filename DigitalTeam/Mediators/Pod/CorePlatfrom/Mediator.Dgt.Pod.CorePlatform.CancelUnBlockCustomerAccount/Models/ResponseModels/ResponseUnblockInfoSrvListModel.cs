using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels
{
    public class ResponseUnblockInfoSrvList
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("issuer")]
        public ResponseBlockedUser Issuer { get; set; }

        [JsonProperty("unblockInfoLetterSrv")]
        public ResponseUnblockInfoLetter UnblockInfoLetterSrv { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

    }
}
