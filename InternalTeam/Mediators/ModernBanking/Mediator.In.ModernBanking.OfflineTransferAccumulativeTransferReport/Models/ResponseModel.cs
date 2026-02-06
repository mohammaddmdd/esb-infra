using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.OfflineTransferAccumulativeTransferReport.Models
{
    public class ResponseModel
    {
        [JsonProperty("totalValidTransactionCount")]
        public string TotalValidTransactionCount { get; set; }

        [JsonProperty("totalCommissionAmount")]
        public string TotalCommissionAmount { get; set; }

        [JsonProperty("totalValidAmount")]
        public string TotalValidAmount { get; set; }
    }
}