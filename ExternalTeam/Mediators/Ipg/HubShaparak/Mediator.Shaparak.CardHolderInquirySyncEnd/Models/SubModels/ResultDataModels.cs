using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Shaparak.CardHolderInquirySyncEnd.Models.SubModels
{
    public class ResultData
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public string RegistrationDate { get; set; }
        public string TransactionDate { get; set; }
        public int? SeqNumber { get; set; }
        public string RefrenceNumber { get; set; }
        public string AdditionalResponseData { get; set; }
        public string CardHolderName { get; set; }
        public string ApprovalCode { get; set; }
        public long? Amount { get; set; }
        public string SecurityFactor { get; set; }

        public static ResultData Set(InputRequest inputRequest, DateTime registrationDateTime)
        {
            if (inputRequest == null)
                return null;

            return new ResultData
            {
                TransactionId = inputRequest.TrackingNumber,
                TransactionDate = (new PersianDateTimeHelper(inputRequest.TransDate)).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RegistrationDate = (new PersianDateTimeHelper(registrationDateTime)).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                SeqNumber = inputRequest.SeqNumber,
                RefrenceNumber = inputRequest.RefNumber,
                CardHolderName = inputRequest.ResultData,
                ApprovalCode = inputRequest.RefNumber,
                Amount = inputRequest.Amount
            };
        }
    }
}
