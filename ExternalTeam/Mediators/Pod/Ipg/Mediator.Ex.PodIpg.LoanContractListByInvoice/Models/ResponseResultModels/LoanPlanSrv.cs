using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class LoanPlanSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("script")]
        public string Script { get; set; }

        [JsonProperty("contract")]
        public LoanContractSrv Contract { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("creator")]
        public LoanPlanCreatorUserSrv Creator { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("interestRate")]
        public decimal? InterestRate { get; set; }

        [JsonProperty("penaltyScript")]
        public string PenaltyScript { get; set; }

        [JsonProperty("cardAccountGroupCode")]
        public string CardAccountGroupCode { get; set; }

        [JsonProperty("default")]
        public bool? Default { get; set; }
    }

    public class PlanListLoanPlanSrv : LoanPlanSrv
    {
    }

    public class DefaultPlanLoanPlanSrv : LoanPlanSrv
    {
    }
}
