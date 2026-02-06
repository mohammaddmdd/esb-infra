using Newtonsoft.Json;

namespace Mediator.In.CCA.RiskAssessment.Models
{
    public class ResponseModel
    {
        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("errors")]
        public List<string> Errors { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }

    public class Data
    {
        [JsonProperty("businessId")]
        public string BusinessId { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("riskAssessmentModelType")]
        public string RiskAssessmentModelType { get; set; }

        [JsonProperty("riskAssessmentModelTitle")]
        public string RiskAssessmentModelTitle { get; set; }

        [JsonProperty("calculateDateTime")]
        public string CalculateDateTime { get; set; }

        [JsonProperty("inherentRisk")]
        public string InherentRisk { get; set; }

        [JsonProperty("isExistCustomerOnSuspectList")]
        public string IsExistCustomerOnSuspectList { get; set; }

        [JsonProperty("suspectInherentRisk")]
        public string SuspectInherentRisk { get; set; }

        [JsonProperty("createdDateTime")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("modifiedDateTime")]
        public string ModifiedDateTime { get; set; }
    }
}