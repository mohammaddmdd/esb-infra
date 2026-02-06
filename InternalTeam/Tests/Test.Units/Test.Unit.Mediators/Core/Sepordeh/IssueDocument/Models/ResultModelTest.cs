using Newtonsoft.Json;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models
{
    public class ResultModelTest
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string Transactiondate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentNumber { get; set; }
    }
}
