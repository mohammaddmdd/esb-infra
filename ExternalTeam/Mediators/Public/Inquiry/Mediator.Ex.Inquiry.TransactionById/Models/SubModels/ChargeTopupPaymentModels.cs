using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Inquiry.TransactionById.Models.SubModels
{
    public class ChargeTopupPayment
    {
        public string Cardnumber { get; set; }
        public bool IsSuccess { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransDate { get; set; }        
        public string Terminal { get; set; }
        public string TransactionType { get; set; }
        public string UnqReferenceNumber { get; set; }
        public long? ChargeCompany { get; set; }        
        public long? CardAmount { get; set; }
        public string Mobile { get; set; }

        public static ChargeTopupPayment Set(ChargeTopupPaymentResponse response)
        {
            if (response is null) return null;

            return new ChargeTopupPayment
            {                
                TransactionType = response.TransactionType,
                Terminal = response.Terminal,
                Cardnumber = response.Cardnumber,
                IsSuccess = response.IsSuccess,
                SeqNumber = response.SeqNumber,
                ReferenceNumber = response.ReferenceNumber,
                TransDate = response.TransDate != null ? new PersianDateTimeHelper(response.TransDate).ToString("yyyy/MM/dd HH:mm:ss") : null,
                CardAmount = response.CardAmount,
                ChargeCompany = response.ChargeCompany,
                Mobile = response.Mobile,
                UnqReferenceNumber = response.UnqReferenceNumber,                
            };
        }
    }
}
