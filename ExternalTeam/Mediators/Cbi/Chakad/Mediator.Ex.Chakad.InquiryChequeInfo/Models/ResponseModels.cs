using Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models
{
    public class Response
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
        public List<HolderResponse> Holders { get; set; }

        [JsonProperty("signers")]
        public List<SignerResponse> Signers { get; set; }

        [JsonProperty("issueDate")]
        public string IssueDate { get; set; }

        [JsonProperty("chain")]
        public List<ChainResponse> Chain { get; set; }
    }

    public class FailedResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class ChakadFailedResponse : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class ChakadFailedValidationResponse : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
