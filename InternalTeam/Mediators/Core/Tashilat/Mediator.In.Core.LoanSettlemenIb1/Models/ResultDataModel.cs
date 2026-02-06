namespace Mediator.In.Core.LoanSettlemenIb1.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }

        public static ResultDataModel Create(List response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                TransactionCode = response.SearchLoanFileVO?.transactionCode,
                TransactionDate = response.SearchLoanFileVO?.requestDateTime
            };
        }
    }
}
