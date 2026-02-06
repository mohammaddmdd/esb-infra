using Mediator.Dgt.Pod.CorePlatform.CashInCheque.InputIssue.Shared;

namespace Mediator.Dgt.Pod.CorePlatform.CashInCheque.InputIssue.Models.IssueDocument
{
    public class IssueItemInput
    {
        public bool IsDebtor { get; set; }

        public string AccountNumber { get; set; }

        public string DocumentItemType { get; set; }

        public long Amount { get; set; }

        public string Comment { get; set; }

        public static IssueItemInput CreateSourceIssue(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new IssueItemInput
            {
                IsDebtor = true,
                AccountNumber = inputRequest.SourceIban,
                DocumentItemType = ConstVariables.DocumentItemTypeDeposit,
                Amount = inputRequest.Amount,
                Comment = $"برداشت از شبا مبدا{inputRequest.SourceIban} بابت وصول چک پادی"
            };
        }

        public static IssueItemInput CreateDestinationIssue(InputRequest inputRequest,
                                                            string destinationAccountNumber)
        {
            if (inputRequest == null)
                return null;

            return new IssueItemInput
            {
                IsDebtor = false,
                AccountNumber = destinationAccountNumber,
                DocumentItemType = ConstVariables.DocumentItemTypeAccount,
                Amount = inputRequest.Amount,
                Comment = $"واریز به حساب واسط وصول چک"
            };
        }
    }
}