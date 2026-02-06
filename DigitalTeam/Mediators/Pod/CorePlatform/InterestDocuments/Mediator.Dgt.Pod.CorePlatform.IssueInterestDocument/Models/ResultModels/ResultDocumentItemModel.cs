using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models.ResultModels
{
    public class ResultDocumentItem
    {
        public long? Id { get; set; }

        public string AccountNumber { get; set; }

        public string DepositAccountNumber { get; set; }

        public string AccountName { get; set; }

        public decimal? Amount { get; set; }

        public bool? Debtor { get; set; }

        public string Description { get; set; }

        public decimal? WithdrawableAccountAmount { get; set; }

        public static ResultDocumentItem Create(ResponseDocumentItem data)
        {
            if (data == null)
                return null;

            return new ResultDocumentItem()
            {
                Id = data.Id,
                AccountNumber = data.AccountNumber,
                AccountName = data.AccountName,
                Amount = data.Amount,
                Debtor = data.Debtor,
                DepositAccountNumber = data.DepositAccountNumber,
                Description = data.Description,
                WithdrawableAccountAmount = data.WithdrawableAccountAmount
            };
        }
    }
}