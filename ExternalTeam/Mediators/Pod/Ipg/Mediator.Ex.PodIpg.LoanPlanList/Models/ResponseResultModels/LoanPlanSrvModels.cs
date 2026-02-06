using System;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels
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
        public UserSrv Creator { get; set; }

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

        [JsonProperty("installmentCount")]
        public long? InstallmentCount { get; set; }

        [JsonProperty("periodCount")]
        public long? PeriodCount { get; set; }

        [JsonProperty("periodType")]
        public string PeriodType { get; set; }
    }
}
