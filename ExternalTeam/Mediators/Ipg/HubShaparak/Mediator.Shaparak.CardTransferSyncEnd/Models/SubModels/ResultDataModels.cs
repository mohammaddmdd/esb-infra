using Mediator.Shaparak.CardTransferSyncEnd.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Shaparak.CardTransferSyncEnd.Models.SubModels
{
    public class ResultData
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public string RegistrationDate { get; set; }
        public string TransactionDate { get; set; }
        public int? SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string AdditionalResponseData { get; set; }
        public long? Amount { get; set; }
        public string SecurityFactor { get; set; }

        public static ResultData Create(InputRequest inputRequest, DateTime regDateTime)
        {
            if (inputRequest == null)
                return null;

            return new ResultData
            {
                Amount = inputRequest.Amount,
                RegistrationDate = (new PersianDateTimeHelper(regDateTime)).ToString(MediatorConst.DateTimeFormat),
                ReferenceNumber = inputRequest.RefNumber != null ? inputRequest.RefNumber.ToString() : string.Empty,
                SeqNumber = inputRequest.SeqNumber,
                TransactionId = inputRequest.TrackingNumber,
                TransactionDate = (new PersianDateTimeHelper(inputRequest.TransDate)).ToString(MediatorConst.DateTimeFormat),
            };
        }
    }
}
