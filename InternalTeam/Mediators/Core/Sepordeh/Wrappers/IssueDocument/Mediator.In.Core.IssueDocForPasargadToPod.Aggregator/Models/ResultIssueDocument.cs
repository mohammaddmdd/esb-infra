 

namespace Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models
{

    public class ResultIssueDocument
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }

    }
 
}
