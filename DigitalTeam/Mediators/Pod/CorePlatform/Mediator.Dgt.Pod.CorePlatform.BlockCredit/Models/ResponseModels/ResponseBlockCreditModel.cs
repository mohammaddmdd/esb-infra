using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResponseModels
{
    public class ResponseBlockCredit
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
        public ResponseUserServer UserServer { get; set; }

        [JsonProperty("creator")]
        public ResponseUserServer Creator { get; set; }

        [JsonProperty("creatorId")]
        public long? CreatorId { get; set; }

        [JsonProperty("usedAmount")]
        public decimal? UsedAmount { get; set; }

        [JsonProperty("remainingAmount")]
        public decimal? RemainingAmount { get; set; }

        [JsonProperty("createDate")]
        public long? CreateDate { get; set; }

        [JsonProperty("blockInfoSrvList")]
        public List<ResponseBlockInfoServer> BlockInfoServerList { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("maskedCellPhoneNumber")]
        public string MaskedCellPhoneNumber { get; set; }

        [JsonProperty("caller")]
        public ResponseUserServer Caller { get; set; }

        [JsonProperty("canUseForCms")]
        public bool? CanUseForCms { get; set; }

        [JsonProperty("paymentTerminalType")]
        public string PaymentTerminalType { get; set; }

    }
}
