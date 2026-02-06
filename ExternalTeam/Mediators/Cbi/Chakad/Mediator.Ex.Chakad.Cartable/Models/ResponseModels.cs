using Mediator.Ex.Chakad.Cartable.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.Cartable.Models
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

        [JsonProperty("bankCode")]
        public long? BankCode { get; set; }

        [JsonProperty("branchCode")]
        public long? BranchCode { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("chequeType")]
        public int? ChequeType { get; set; }

        [JsonProperty("chequeMedia")]
        public int? ChequeMedia { get; set; }

        [JsonProperty("chequeStatus")]
        public int? ChequeStatus { get; set; }

        [JsonProperty("guaranteeStatus")]
        public int? GuaranteeStatus { get; set; }

        [JsonProperty("blockStatus")]
        public int? BlockStatus { get; set; }

        [JsonProperty("locked")]
        public int? Locked { get; set; }

        [JsonProperty("shared")]
        public string Shared { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("toIban")]
        public string ToIban { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("chequeOwner")]
        public List<ChequeOwnerResponse> ChequeOwner { get; set; }
    }

    public class BaseUnsuccessResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class UnsuccessResponse : BaseUnsuccessResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class UnsuccessValidationResponse : BaseUnsuccessResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
