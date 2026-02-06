using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.InquiryPayaWithTransactionId.Order.Models
{
    public class ResultDataModel
    {
        public string TransactionNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public long? Amount { get; set; }
        public string BankName { get; set; }
        public string State { get; set; }
        public int? BranchId { get; set; }

        public static ResultDataModel Create(ResultData resultData)
        {
            if (resultData == null)
            {
                return null;
            }
            var transactionDateTime = resultData.TransactionDateTime?.Split("-");
            string transactionDate = string.Empty;
            string transactionTime = string.Empty;

            if (transactionDateTime != null && transactionDateTime.Length == 2)
            {
                transactionDate = transactionDateTime[0];
                transactionTime = transactionDateTime[1];
            }
            return new ResultDataModel
            {
                TransactionNumber = resultData.RefrenceNumber,
                TransactionDate = transactionDate,
                TransactionTime = transactionTime,
                Amount = resultData.Amount.ToSafeLong(),
                BankName = resultData.BankSwiftCode,
                State = resultData.State,
                BranchId = resultData.BranchCode.ToSafeInt()
            };
        }
    }
}
