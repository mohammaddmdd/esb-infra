using Newtonsoft.Json;

namespace Mediator.In.Samsonite.ReverseIssueDocument.Models
{
    public class OutputRequestModel
    {
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }
    }
}
