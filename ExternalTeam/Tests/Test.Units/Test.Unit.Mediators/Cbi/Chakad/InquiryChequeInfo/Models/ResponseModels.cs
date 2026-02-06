using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models
{
    public class ResponseTest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("serialNo")]
        public string SerialNo { get; set; }

        [JsonProperty("seriesNo")]
        public string SeriesNo { get; set; }

        [JsonProperty("fromIban")]
        public string FromIban { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("reason")]
        public int? Reason { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("currency")]
        public int? Currency { get; set; }

        [JsonProperty("chequeStatus")]
        public int? ChequeStatus { get; set; }

        [JsonProperty("guaranteeStatus")]
        public int? GuaranteeStatus { get; set; }

        [JsonProperty("blockStatus")]
        public int? BlockStatus { get; set; }

        [JsonProperty("locked")]
        public int? Locked { get; set; }

        [JsonProperty("holders")]
        public List<HolderResponseTest> Holders { get; set; }

        [JsonProperty("signers")]
        public List<SignerResponseTest> Signers { get; set; }

        [JsonProperty("issueDate")]
        public string IssueDate { get; set; }

        [JsonProperty("chain")]
        public List<ChainResponseTest> Chain { get; set; }
    }

    public class FailedResponseTest
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class ChakadFailedResponseTest : FailedResponseTest
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class ChakadFailedValidationResponseTest : FailedResponseTest
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
