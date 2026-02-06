using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetLoansMergedSepah.Models
{
    public class ResponseModel
    {
        [JsonProperty("bankExclusiveStatusCode")]
        public string BankExclusiveStatusCode { get; set; }
        [JsonProperty("bankExclusiveStatusName")]
        public string BankExclusiveStatusName { get; set; }
        [JsonProperty("transactionDate")]
        public string transactionDate { get; set; }
        [JsonProperty("results")]
        public Response[] Results { get; set; }
    }
    public class Response
    {
        [JsonProperty("fullName")]
        public string FullName { get; set; }
        [JsonProperty("contractNumber")]
        public string ContractNumber { get; set; }
        [JsonProperty("facilitiesProductType")]
        public string FacilitiesProductType { get; set; }
        [JsonProperty("OriginalValueOfLoan")]
        public string OriginalValueOfLoan { get; set; }
        [JsonProperty("rate")]
        public string Rate { get; set; }
        [JsonProperty("interest")]
        public string Interest { get; set; }
        [JsonProperty("branchName")]
        public string BranchName { get; set; }
        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }
        [JsonProperty("receiveDate")]
        public string ReceiveDate { get; set; }
        [JsonProperty("finishDate")]
        public string FinishDate { get; set; }
        [JsonProperty("installmentAmount")]
        public string InstallmentAmount { get; set; }
        [JsonProperty("installmentsCount")]
        public int InstallmentsCount { get; set; }
        [JsonProperty("installmentsGap")]
        public int InstallmentsGap { get; set; }
        [JsonProperty("firstInstallmentDate")]
        public string FirstInstallmentDate { get; set; }
        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }
        [JsonProperty("debtBalance")]
        public string DebtBalance { get; set; }
    }
    public class UnsuccessResponseModel
    {
        [JsonProperty("validations")]
        public Dictionary<string, List<string>> Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
