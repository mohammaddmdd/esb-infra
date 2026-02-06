using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class DelegationRuleShortSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("period")]
        public string Period { get; set; }

        [JsonProperty("periodCount")]
        public long? PeriodCount { get; set; }

        [JsonProperty("startDate")]
        public long? StartDate { get; set; }

        [JsonProperty("expireDate")]
        public long? ExpireDate { get; set; }

        [JsonProperty("ownerUser")]
        public UserSrv OwnerUser { get; set; }

        [JsonProperty("ownerGuild")]
        public GuildSrv OwnerGuild { get; set; }

        [JsonProperty("ownerWallet")]
        public string OwnerWallet { get; set; }

        [JsonProperty("user")]
        public UserSrv User { get; set; }

        [JsonProperty("permittedGuildList")]
        public List<GuildSrv> PermittedGuildList { get; set; }

        [JsonProperty("permittedBusinessList")]
        public List<BusinessSoftSrv> PermittedBusinessList { get; set; }

        [JsonProperty("permittedProductList")]
        public List<ProductShortSrv> PermittedProductList { get; set; }

        [JsonProperty("allGuildsPermitted")]
        public bool? AllGuildsPermitted { get; set; }

        [JsonProperty("allBusinessesPermitted")]
        public bool? AllBusinessesPermitted { get; set; }

        [JsonProperty("allProductsPermitted")]
        public bool? AllProductsPermitted { get; set; }

        [JsonProperty("currency")]
        public CurrencySrv Currency { get; set; }

        [JsonProperty("usedAmount")]
        public decimal? UsedAmount { get; set; }

        [JsonProperty("remainingAmount")]
        public decimal? RemainingAmount { get; set; }

        [JsonProperty("statementSrv")]
        public DelegationRuleStatementSrv StatementSrv { get; set; }

        [JsonProperty("transferred")]
        public bool? Transferred { get; set; }

        [JsonProperty("targetUser")]
        public UserSrv TargetUser { get; set; }

        [JsonProperty("creditBlock")]
        public CreditBlockSrv CreditBlock { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("default")]
        public bool? Default { get; set; }
    }
}
