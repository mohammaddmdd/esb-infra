using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.FinancialPenalty.Models.SubModels
{
    public class ResultValue
    {
        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Family")]
        public string Family { get; set; }

        [JsonProperty("NationalityCode")]
        public string NationalCode { get; set; }

        [JsonProperty("SexType")]
        public int? SexType { get; set; }

        [JsonProperty("Amount")]
        public long? Amount { get; set; }

        [JsonProperty("ExecuteCount")]
        public long? ExecuteCount { get; set; }

        [JsonProperty("NotExecuteCount")]
        public long? NotExecuteCount { get; set; }

        [JsonProperty("ExecuteSumPenalty")]
        public long? ExecuteSumPenalty { get; set; }

        [JsonProperty("NotExecuteSumPenalty")]
        public long? NotExecuteSumPenalty { get; set; }

        [JsonProperty("SSAAExecuteCount")]
        public long? SSAAExecuteCount { get; set; }

        [JsonProperty("NotSSAAExecuteCount")]
        public long? NotSSAAExecuteCount { get; set; }

        [JsonProperty("SSAAExecuteSumPenalty")]
        public long? SSAAExecuteSumPenalty { get; set; }

        [JsonProperty("SSAANotExecuteSumPenalty")]
        public long? SSAANotExecuteSumPenalty { get; set; }

        [JsonProperty("InsolvencyCount")]
        public long? InsolvencyCount { get; set; }

        [JsonProperty("InsolvencySumPenalty")]
        public long? InsolvencySumPenalty { get; set; }

        [JsonProperty("BunkruptcyCount")]
        public long? BunkruptcyCount { get; set; }

        [JsonProperty("BunkruptcySumPenalty")]
        public long? BunkruptcySumPenalty { get; set; }

        [JsonProperty("JudInsolvencyJudgePriceCount")]
        public long? JudInsolvencyJudgePriceCount { get; set; }

        [JsonProperty("JudInsolvencyMahkomCount")]
        public long? JudInsolvencyMahkomCount { get; set; }

        [JsonProperty("JudInsolvencyJudgePriceSumPenalty")]
        public long? JudInsolvencyJudgePriceSumPenalty { get; set; }

        [JsonProperty("JudInsolvencyMahkomSumPenalty")]
        public long? JudInsolvencyMahkomSumPenalty { get; set; }
    }
}
