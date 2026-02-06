using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels
{
    public class LoanContractSoftSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("guarantor")]
        public string Guarantor { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("grantor")]
        public LoanGrantorSrv Grantor { get; set; }

        [JsonProperty("loanGrantorCeiling")]
        public long? LoanGrantorCeiling { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("endDate")]
        public long? EndDate { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("versionNumber")]
        public string VersionNumber { get; set; }

        [JsonProperty("commissionRate")]
        public decimal? CommissionRate { get; set; }
    }   
}
