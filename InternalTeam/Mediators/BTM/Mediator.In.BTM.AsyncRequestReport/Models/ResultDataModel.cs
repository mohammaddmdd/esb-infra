namespace Mediator.In.BTM.AsyncRequestReport.Models
{
    public class ResultDataModel
    {
        public string TransactionStatus { get; set; }
        public string TransactionKind { get; set; }
        public string ErrorMessege { get; set; }
        public string Result { get; set; }

        public static ResultDataModel Create(string transactionKind)
        {
            return new ResultDataModel
            {
                TransactionStatus = "InProgress",
                TransactionKind = transactionKind,
                ErrorMessege = "تراکنش در حال انجام است لطفا دقایقی دیگر مجددا برای دریافت نتیجه تراکنش اقدام نمایید",
                Result = null
            };
        }
    }
}
