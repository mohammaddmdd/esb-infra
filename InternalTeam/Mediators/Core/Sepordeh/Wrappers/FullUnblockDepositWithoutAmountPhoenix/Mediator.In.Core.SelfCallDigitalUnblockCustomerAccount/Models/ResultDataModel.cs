namespace Mediator.In.Core.SelfCallDigitalUnblockCustomerAccount.Models
{
    public class ResultDataModel
    {
        public ResultDataModel(string transactionDate)
        {
            TransactionDate= transactionDate;
        }
        public string TransactionDate { get; set; }
    }
}