namespace Mediator.In.Core.IssueDocForPasargadToPod.Start.Models
{
    public class IssueInterestRequestModel
    {
        public string Description { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DestinationDepositNumber { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; }
        public string TransactionId { get; set; }

    }

}
