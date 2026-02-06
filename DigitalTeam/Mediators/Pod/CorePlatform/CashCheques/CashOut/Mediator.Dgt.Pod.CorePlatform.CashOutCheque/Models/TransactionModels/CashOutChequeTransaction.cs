using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.TransactionModels.CashInCheque;

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Models.TransactionModels
{
    public class CashOutChequeTransaction : TransactionObject
    {
        public string TransactionId { get; set; }

        public decimal? Amount { get; set; }

        public string DestinationIban { get; set; }

        public string SourceIban { get; set; }

        public string SayadId { get; set; }

        public string ReferenceNumber { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string CashType { get; set; }

        public static CashOutChequeTransaction Create(InputRequest inputRequest)
        {
            return new CashOutChequeTransaction
            {
                Amount = inputRequest.Amount,
                DestinationIban = inputRequest.DestinationIban,
                SayadId = inputRequest.SayadId,
                SourceIban = inputRequest.SourceIban,
                TransactionId = inputRequest?.TransactionId,
                CashType = CashChequeType.CashOut.ToString()
            };
        }
    }
}