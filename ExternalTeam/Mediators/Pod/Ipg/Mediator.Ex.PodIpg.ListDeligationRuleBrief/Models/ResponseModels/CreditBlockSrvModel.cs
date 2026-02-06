using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class CreditBlockSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("businessIds")]
        public long[] BusinessIds { get; set; }

        [JsonProperty("productIds")]
        public long[] ProductIds { get; set; }

        [JsonProperty("guildCodes")]
        public List<GuildSrv> GuildCodes { get; set; }

        [JsonProperty("hashCode")]
        public string HashCode { get; set; }

        [JsonProperty("userSrv")]
        public UserSrv UserSrv { get; set; }

        [JsonProperty("creator")]
        public UserSrv Creator { get; set; }

        [JsonProperty("creatorId")]
        public long? CreatorId { get; set; }

        [JsonProperty("usedAmount")]
        public decimal? UsedAmount { get; set; }

        [JsonProperty("remainingAmount")]
        public decimal? RemainingAmount { get; set; }

        [JsonProperty("createDate")]
        public string CreateDate { get; set; }

        [JsonProperty("unBlockDate")]
        public string UnBlockDate { get; set; }

        [JsonProperty("blockInfoSrvList")]
        public List<BlockInfoSrv> BlockInfoSrvList { get; set; }

        [JsonProperty("paymentTerminalType")]
        public string PaymentTerminalType { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("maskedCellPhoneNumber")]
        public string MaskedCellPhoneNumber { get; set; }

        [JsonProperty("caller")]
        public UserSrv Caller { get; set; }
    }
}
