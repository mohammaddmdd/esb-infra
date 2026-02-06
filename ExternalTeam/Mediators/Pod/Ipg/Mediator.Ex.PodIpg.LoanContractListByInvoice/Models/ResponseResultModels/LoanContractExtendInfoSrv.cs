using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class LoanContractExtendInfoSrv
    {
        [JsonProperty("maximumExtendingCount")]
        public long? MaximumExtendingCount { get; set; }
        [JsonProperty("minimumExtendingDuration")]
        public long? MinimumExtendingDuration { get; set; }
        [JsonProperty("maximumExtendingDuration")]
        public long? MaximumExtendingDuration { get; set; }
        [JsonProperty("minimumDueDateIntervalDuration")]
        public long? MinimumDueDateIntervalDuration { get; set; }
        [JsonProperty("extendedCommissionRate")]
        public decimal? ExtendedCommissionRate { get; set; }
        [JsonProperty("extendPayItem")]
        public List<string> ExtendPayItem { get; set; }
        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }
    }
}