using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels
{
    public class ResponseCreditsBlocked
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("businessIds")]
        public List<long> BusinessIds { get; set; }

        [JsonProperty("productIds")]
        public List<long> ProductIds { get; set; }

        [JsonProperty("guildCodes")]
        public List<ResponseGuildCode> GuildCodes { get; set; }

        [JsonProperty("hashCode")]
        public string HashCode { get; set; }

        [JsonProperty("userSrv")]
        public ResponseUser User { get; set; }

        [JsonProperty("creator")]
        public ResponseCreator Creator { get; set; }

        [JsonProperty("creatorId")]
        public long? CreatorId { get; set; }

        [JsonProperty("usedAmount")]
        public decimal? UsedAmount { get; set; }

        [JsonProperty("remainingAmount")]
        public decimal? RemainingAmount { get; set; }

        [JsonProperty("createDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("maskedCellPhoneNumber")]
        public string MaskedCellPhoneNumber { get; set; }

        [JsonProperty("caller")]
        public ResponseCaller Caller { get; set; }

        [JsonProperty("canUseForCms")]
        public bool? CanUseForCms { get; set; }

        [JsonProperty("blockInfoSrvList")]
        public List<ResponseBlockInfo> BlockInfos { get; set; }
    }
}
