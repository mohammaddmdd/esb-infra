namespace Mediator.Ex.Chakad.ChequeIssue.App.Order.Models.SubModels
{
    public class ChequeIssueInputRequest
    {
        public InputCheque Cheque { get; set; }

        public InputSign Sign { get; set; }

        public string TransactionId { get; set; }
    }
}
