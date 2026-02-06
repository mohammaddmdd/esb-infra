using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.TransactionCeilingInfo.Models
{
    public class ResponseModel
    {
        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("sourceTransfer")]
        public Transfer SourceTransfer { get; set; }

        [JsonProperty("destTransfer")]
        public Transfer DestTransfer { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("periodType")]
        public string PeriodType { get; set; }

        [JsonProperty("allowableAmount")]
        public string AllowableAmount { get; set; }

        [JsonProperty("sumAmount")]
        public string SumAmount { get; set; }

        [JsonProperty("remainAmount")]
        public string RemainAmount { get; set; }
    }

    public class Transfer
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }
}
