using Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResultModels
{
    public class ResultBillInfo
    {
        public string ReferenceNumber { get; set; }

        public string TrackerId { get; set; }

        public string TransactionDate { get; set; }

        public string BillId { get; set; }

        public string PaymentId { get; set; }

        public decimal? Amount { get; set; }

        public int? Status { get; set; }

        public long? BillPaymentCodeId { get; set; }

        public static ResultBillInfo Create(ResponseBillInfo data)
        {
            if (data == null)
                return null;

            return new ResultBillInfo()
            {
                ReferenceNumber = data.ReferenceNumber,
                TrackerId = data.TrackId,
                TransactionDate = data.TransactionDate,
                BillId = data.BillId,
                PaymentId = data.PaymentId,
                Amount = data.Amount,
                Status = data.Status,
                BillPaymentCodeId = data.BillPaymentCodeId
            };
        }
    }
}
