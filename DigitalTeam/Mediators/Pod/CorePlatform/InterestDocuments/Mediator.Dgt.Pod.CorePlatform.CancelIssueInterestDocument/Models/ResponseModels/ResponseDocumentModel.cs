using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CancelIssueInterestDocument.Models.ResponseModels
{
    public class ResponseDocument
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("issuanceDate")]
        public long? IssuanceDate { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("documentItemSrvs")]
        public List<ResponseDocumentItem> DocumentItems { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("txNumber")]
        public string TxNumber { get; set; }
    }
}