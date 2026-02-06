using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseDebtorProfile
    {
        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("disableCycleCount")]
        public long? DisableCycleCount { get; set; }

        [JsonProperty("disableCycleType")]
        public long? DisableCycleType { get; set; }

        [JsonProperty("blockCycleCount")]
        public long? BlockCycleCount { get; set; }

        [JsonProperty("blockCycleType")]
        public long? BlockCycleType { get; set; }

        [JsonProperty("reactivation")]
        public bool? Reactivation { get; set; }

        [JsonProperty("maxBlockCount")]
        public long? MaxBlockCount { get; set; }

        [JsonProperty("debtLimitFormulaStr")]
        public string DebtLimitFormulaStr { get; set; }

        [JsonProperty("userReactivationType")]
        public long? UserReactivationType { get; set; }

        [JsonProperty("authUnblockCycleCount")]
        public long? AuthUnblockCycleCount { get; set; }

        [JsonProperty("authUnblockCycleType")]
        public long? AuthUnblockCycleType { get; set; }

        [JsonProperty("authSettledCycleCount")]
        public long? AuthSettledCycleCount { get; set; }

        [JsonProperty("authSettledCycleType")]
        public long? AuthSettledCycleType { get; set; }

        [JsonProperty("immediateUnblock")]
        public bool? ImmediateUnblock { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }
    }
}
