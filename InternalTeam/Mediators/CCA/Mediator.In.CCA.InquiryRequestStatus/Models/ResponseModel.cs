using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.InquiryRequestStatus.Models
{
    public class ResponseModel
    {
        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("rsCode")]
        public string RsCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public List<string> Errors { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }

    public partial class Data
    {
        [JsonProperty("requestTitle")]
        public string RequestTitle { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("totalDetailCount")]
        public string TotalDetailCount { get; set; }

        [JsonProperty("successfulDetailsCount")]
        public string SuccessfulDetailsCount { get; set; }

        [JsonProperty("failedDetailsCount")]
        public string FailedDetailsCount { get; set; }

        [JsonProperty("requestDetails")]
        public RequestDetail[] RequestDetails { get; set; }
    }

    public partial class RequestDetail
    {
        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("customerId")]
        public string CustomerId { get; set; }

        [JsonProperty("customerName")]
        public string CustomerName { get; set; }

        [JsonProperty("grantDateTime")]
        public string GrantDateTime { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("installmentCount")]
        public string InstallmentCount { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("workStage")]
        public string WorkStage { get; set; }

        [JsonProperty("loanNumber")]
        public string LoanNumber { get; set; }

        [JsonProperty("assuranceSerial")]
        public string AssuranceSerial { get; set; }

        [JsonProperty("hasAutomaticInstallmentPayment")]
        public object HasAutomaticInstallmentPayment { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
}
