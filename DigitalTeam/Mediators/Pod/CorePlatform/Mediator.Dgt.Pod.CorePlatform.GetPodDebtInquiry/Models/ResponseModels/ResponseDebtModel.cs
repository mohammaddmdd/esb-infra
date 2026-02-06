using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetPodDebtInquiry.Models.ResponseModels
{
    public class ResponseDebt
    {
        [JsonProperty("contractId")]
        public long? ContractId { get; set; }

        [JsonProperty("loanId")]
        public long? LoanId { get; set; }

        [JsonProperty("deferredInstallmentAmount")]
        public decimal? DeferredInstallmentAmount { get; set; }

        [JsonProperty("deferredInstallmentCount")]
        public long? DeferredInstallmentCount { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("contractName")]
        public string ContractName { get; set; }
    }
}