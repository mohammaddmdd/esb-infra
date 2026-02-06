using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Shared;

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Result.Models.IssueDocument
{
    public class InputIssueItem
    {
        public bool IsDebtor { get; set; }

        public string AccountNumber { get; set; }

        public string DocumentItemType { get; set; }

        public long Amount { get; set; }

        public string Comment { get; set; }

        public static InputIssueItem CreateSourceIssue(InputRequest inputRequest, string sourceAccountNumber)
        {
            if (inputRequest == null)
                return null;

            return new InputIssueItem
            {
                IsDebtor = true,
                AccountNumber = sourceAccountNumber,
                DocumentItemType = ConstVariables.AccountDocumentItemType,
                Amount = inputRequest.Amount,
                Comment = $"برداشت از شبا مبدا {sourceAccountNumber} بابت نقد شدن چک پادی",
            };
        }

        public static InputIssueItem CreateDestinationIssue(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new InputIssueItem
            {
                IsDebtor = false,
                AccountNumber = string.IsNullOrWhiteSpace(inputRequest.DestinationAccountNumber) ? inputRequest.DestinationIban : inputRequest.DestinationAccountNumber,
                DocumentItemType = inputRequest.DestinationIban.ToLower().Contains("irr") ? ConstVariables.AccountDocumentItemType:ConstVariables.DepositDocumentItemType ,
                Amount = inputRequest.Amount,
                Comment = $"واریز به حساب {inputRequest.DestinationIban}"
            };
        }
    }
}