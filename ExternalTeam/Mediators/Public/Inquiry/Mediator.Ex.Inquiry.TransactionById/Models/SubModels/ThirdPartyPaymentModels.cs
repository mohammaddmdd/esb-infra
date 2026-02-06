using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Inquiry.TransactionById.Models.SubModels
{
    public class ThirdPartyPayment
    {
        public string Cardnumber { get; set; }
        public bool IsSuccess { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransDate { get; set; }
        public long? Amount { get; set; }
        public string CompanyName { get; set; }
        public string Terminal { get; set; }
        public string TransactionType { get; set; }

        public static ThirdPartyPayment Set(ThirdPartyPaymentResponse response)
        {
            if (response is null) return null;

            return new ThirdPartyPayment
            {
                Amount = response.Amount,
                CompanyName = response.CompanyName,
                TransactionType = response.TransactionType,
                Terminal = response.Terminal,
                Cardnumber = response.Cardnumber,
                IsSuccess = response.IsSuccess,
                SeqNumber = response.SeqNumber,
                ReferenceNumber = response.ReferenceNumber,
                TransDate = response.TransDate != null ? new PersianDateTimeHelper(response.TransDate).ToString("yyyy/MM/dd HH:mm:ss") : null
            };
        }
    }
}
