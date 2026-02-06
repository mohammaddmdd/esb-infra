using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.IPG.Report.DbLayer.Models;
using Mediator.IPG.Report.Helpers;
using Mediator.IPG.Report.Shared;

namespace Mediator.IPG.Report.Models.SubModels
{
    public class ResultData
    {
        public long? Amount { get; set; }
        public string MaskedCardNumber { get; set; }
        public string ClientIP { get; set; }
        public long? ReferenceNumber { get; set; }
        public long? SeqCounter { get; set; }
        public string TransactionId { get; set; }
        public long? TermID { get; set; }
        public string UnqReferenceNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransKind { get; set; }
        public string State { get; set; }
        public string DestCardName { get; set; }

        public static ResultData Create(IpgTransaction response, bool isTransactionRevesed)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Amount = response.Amount,
                MaskedCardNumber = response.MaskedCardNumber,
                ClientIP = response.ClientIP,
                ReferenceNumber = response.ReferenceNumber,
                SeqCounter = response.SeqCounter,
                State = (isTransactionRevesed ? TransactionState.Reversed : (response.IsSuccess == 1 ? TransactionState.Success : TransactionState.Unsuccess)).ToString(),
                TermID = response.TermID.ToSafeLong(),
                TransactionDate = response.TransactionDate.ToFaDateTime(),
                TransactionId = response.TransactionId,
                TransKind = ((Transactionkind)response.TransKind).ToString(),
                UnqReferenceNumber = response.UnqReferenceNumber,
                DestCardName = response.DestCardName,
            };
        }
    }
}
