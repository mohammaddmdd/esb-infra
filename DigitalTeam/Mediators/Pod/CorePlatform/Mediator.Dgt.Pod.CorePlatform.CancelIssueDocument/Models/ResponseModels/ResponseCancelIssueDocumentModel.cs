using MMediator.Dgt.Pod.CorePlatform.CancelIssueDocument.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CancelIssueDocument.Models.ResponseModels
{
    public class ResponseCancelIssueDocument
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("issuanceDate")]
        public long? IssuanceDate { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("documentItemSrvs")]
        public List<ResponseDocumentItem> DocumentItemSrvs { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("txNumber")]
        public string TxNumber { get; set; }
    }
}
