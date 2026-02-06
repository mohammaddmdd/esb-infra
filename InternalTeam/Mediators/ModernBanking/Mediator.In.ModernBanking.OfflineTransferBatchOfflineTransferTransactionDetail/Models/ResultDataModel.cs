using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.OfflineTransferBatchOfflineTransferTransactionDetail.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.Transactions.Select(item => new ResultData
                {
                    DestinationNumber = item.DestinationNumber,
                    DestinationHolderFullName = item.DestinationHolderFullName,
                    Amount = item.Amount,
                    FinalMessage = item.FinalMessage,
                    Comment = item.Comment,
                    PaymentId = item.PaymentId,
                    TransactionDate = item.TransactionDate,
                    TransactionDescription = item.TransactionDescription,
                    Errors = item.Errors
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string DestinationNumber { get; set; }
        public string DestinationHolderFullName { get; set; }
        public string Amount { get; set; }
        public string FinalMessage { get; set; }
        public string Comment { get; set; }
        public string PaymentId { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionDescription { get; set; }
        public List<string> Errors { get; set; }
    }
}