using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.Cartable.Models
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
    }

    public class BaseUnsuccessResponseTest
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }

    public class UnsuccessResponseTest : BaseUnsuccessResponseTest
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    public class UnsuccessValidationResponseTest : BaseUnsuccessResponseTest
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
