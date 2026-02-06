using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Models.SubModels
{
    public class ResultDataTest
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

        public static ResultDataTest Set(ResponseTest response, DateTime registrationDateTime)
        {
            if (response == null)
                return null;

            return new ResultDataTest
            {
                TransactionId = response.TrackingNumber,
                TransactionDate = (new PersianDateTimeHelper(response.TransDate)).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RegistrationDate = (new PersianDateTimeHelper(registrationDateTime)).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                SeqNumber = response.SeqNumber,
                RefrenceNumber = response.RefNumber,
                CardHolderName = response.ResultData,
                ApprovalCode = response.RefNumber,
                Amount = response.Amount
            };
        }
    }
}
