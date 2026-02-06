using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Inquiry.TransactionById.Models.SubModels
{
    public class BillPayment
    {
        public string Cardnumber { get; set; }
        public bool IsSuccess { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransDate { get; set; }
        public string BillIdentification { get; set; }
        public string PaymentIdentification { get; set; }
        public string Terminal { get; set; }
        public string TransactionType { get; set; }

        public static BillPayment Set(BillPaymentResponse response)
        { 
            if(response is null) return null;

            return new BillPayment
            {
                BillIdentification = response.BillIdentification,
                PaymentIdentification = response.PaymentIdentification,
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
