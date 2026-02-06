using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResponseResultModels
{
    public class ResponseVoucherShorterSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("creditAmount")]
        public decimal? CreditAmount { get; set; }

        [JsonProperty("discountPercentage")]
        public decimal? DiscountPercentage { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("expireDate")]
        public long? ExpireDate { get; set; }

        [JsonProperty("usedAmount")]
        public decimal? UsedAmount { get; set; }

        [JsonProperty("type")]
        public long? Type { get; set; }

        [JsonProperty("perUserUsageLimitCount")]
        public long? PerUserUsageLimitCount { get; set; }

        [JsonProperty("used")]
        public bool? Used { get; set; }
    }
}
