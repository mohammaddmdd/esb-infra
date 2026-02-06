using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Models.SubModels
{
    public class ResultDataTest
    {
        public TransactionState? State { get; set; }
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public string RegistrationDate { get; set; }
        public int? SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public long? Amount { get; set; }
        public static ResultDataTest Set(PayOrderResultDataTest model, string tid, TransactionState? state)
        {
            return new ResultDataTest
            {
                State = state,
                TransactionId = tid,
                TransactionDate = model?.TransactionDate,
                RegistrationDate = model?.RegistrationDate,
                SeqNumber = model?.SeqNumber,
                ReferenceNumber = model?.ReferenceNumber,
                Amount = model?.Amount
            };
        }

        public static ResultDataTest Set(string tid, long? amount, DateTime? reqDateTime, TransactionState? state)
        {
            return new ResultDataTest
            {
                State = state,
                TransactionId = tid,
                RegistrationDate = reqDateTime != null ? (new PersianDateTimeHelper(reqDateTime)).ToString("yyyy/MM/dd HH:mm:ss.fff") : null,
                Amount = amount
            };
        }
    }

    public class PayOrderResultDataTest
    {
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public string RegistrationDate { get; set; }
        public int? SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string AdditionalResponseData { get; set; }
        public string TrackingNumber { get; set; }
        public long? Amount { get; set; }
    }
}
