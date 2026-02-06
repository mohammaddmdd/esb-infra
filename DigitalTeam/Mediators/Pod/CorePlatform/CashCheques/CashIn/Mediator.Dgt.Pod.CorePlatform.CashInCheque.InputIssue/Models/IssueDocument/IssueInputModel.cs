using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CashInCheque.InputIssue.Models.IssueDocument
{
    public class IssueInput
    {
        public string TransactionId { get; set; }

        public string DocumentTitle { get; set; }

        public List<IssueItemInput> DocumentItem { get; set; }

        public static IssueInput Create(InputRequest inputRequest,
                                        string documentTitle,
                                        IssueItemInput sourceIssue,
                                        IssueItemInput destinationIssue)
        {
            if (inputRequest == null || sourceIssue == null || destinationIssue == null)
                return null;

            var result = new IssueInput()
            {
                DocumentTitle = documentTitle,
                TransactionId = inputRequest.TransactionId
            };

            result.DocumentItem = new List<IssueItemInput>
            {
                sourceIssue,
                destinationIssue
            };

            return result;
        }
    }
}