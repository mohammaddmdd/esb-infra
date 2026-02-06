using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Helpers;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models.SubModels
{
    public class ResultDataTest
    {
        public string TransactionId { get; set; }
        public string ShaparakTID { get; set; }
        public string RegistrationDate { get; set; }
        public string TransactionDate { get; set; }
        public int SeqNumber { get; set; }
        public string RefrenceNumber { get; set; }
        public string AdditionalResponseData { get; set; }
        public string CardHolderName { get; set; }
        public string ApprovalCode { get; set; }
        public long Amount { get; set; }
        public string SecurityFactor { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest
            {
                TransactionId = response.TrackingNumber,
                ShaparakTID = response.TransactionId,
                RegistrationDate = (new PersianDateTimeHelper(response.RegistrationDate.GetLocalTimeFromUtcByMilliSec())).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                TransactionDate = (new PersianDateTimeHelper(response.TransactionDate.GetLocalTimeFromUtcByMilliSec())).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                SeqNumber = response.Stan.ToSafeInt(),
                RefrenceNumber = response.Rrn,
                AdditionalResponseData = response.AdditionalResponseData,
                CardHolderName = response.CardHolderName,
                ApprovalCode = response.ApprovalCode,
                Amount = response.Amount.ToSafeLong(),
                SecurityFactor = response.SecurityFactor
            };
        }
    }
}
