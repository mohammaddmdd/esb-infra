namespace Mediator.In.Core.SearchLoanFileByTransactionId.Models
{
    public class ResultDataModel
    {
        public string Number { get; set; }
        public string TransactionNumber { get; set; }

        public static ResultDataModel Create(SearchLoanFileVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Number = responseModel.Number,
                TransactionNumber = responseModel.TransactionNumber,
            };
        }
    }
}

