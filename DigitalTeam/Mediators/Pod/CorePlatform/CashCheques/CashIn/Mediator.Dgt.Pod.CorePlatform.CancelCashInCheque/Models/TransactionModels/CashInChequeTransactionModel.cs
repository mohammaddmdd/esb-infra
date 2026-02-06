using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelCashInCheque.Models.TransactionModels
{
    public class CashInChequeTransaction : TransactionObject
    {
        public string TransactionId { get; set; }

        public decimal? Amount { get; set; }

        public string DestinationIban { get; set; }

        public string SourceIban { get; set; }

        public string SayadId { get; set; }

        public string ReferenceNumber { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public DateTime InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string CashType { get; set; }

        public static CashInChequeTransaction Create(InputRequest inputRequest)
        {
            return new CashInChequeTransaction
            {
                Amount = inputRequest.Amount,
                DestinationIban = inputRequest.DestinationIban,
                SayadId = inputRequest.SayadId,
                SourceIban = inputRequest.SourceIban,
                TransactionId = inputRequest.TransactionId,
                CashType = inputRequest.CashType,
                InsertDate = inputRequest.InsertDate
            };
        }
    }
}
