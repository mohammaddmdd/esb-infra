namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Models.IssueDocument
{
    public class InputIssue
    {
        public string TransactionId { get; set; }

        public string DocumentTitle { get; set; }

        public List<InputIssueItem> DocumentItem { get; set; }

        public static InputIssue Create(InputRequest inputRequest,
                                        string documentTitle,
                                        InputIssueItem sourceIssue,
                                        InputIssueItem destinationIssue)
        {
            if (inputRequest == null || sourceIssue == null || destinationIssue == null)
                return null;

            var result = new InputIssue()
            {
                DocumentTitle = documentTitle,
                TransactionId = inputRequest.TransactionId
            };

            result.DocumentItem = new List<InputIssueItem>
            {
                sourceIssue,
                destinationIssue
            };

            return result;
        }
    }
}