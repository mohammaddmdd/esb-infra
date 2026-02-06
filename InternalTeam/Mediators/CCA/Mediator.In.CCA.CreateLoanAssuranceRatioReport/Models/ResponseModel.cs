using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.CreateLoanAssuranceRatioReport.Models
{
    public class ResponseModel
    {
        [JsonProperty("isSuccess")]
        public string IsSuccess { get; set; }
        [JsonProperty("rsCode")]
        public string RsCode { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("errors")]
        public List<string> Errors { get; set; }
        [JsonProperty("data")]
        public List<Data> Data { get; set; }
    }

    public class Data
    {
        [JsonProperty("loanAssuranceRatioReportId")]
        public string LoanAssuranceRatioReportId { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("currentValue")]
        public string CurrentValue { get; set; }
        [JsonProperty("comparisonValue")]
        public string ComparisonValue { get; set; }
        [JsonProperty("isReal")]
        public string IsReal { get; set; }
        [JsonProperty("priority")]
        public string Priority { get; set; }
    }
}
