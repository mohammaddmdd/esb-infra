using Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Extensions;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResultModels
{
    public class ResultLastBillImageData
    {

        public long? BillIdentifier { get; set; }

        public long? PaymentIdentifier { get; set; }

        public string Extension { get; set; }

        public string PaymentDeadLine { get; set; }

        public string Document { get; set; } //base64

        public string CompanyName { get; set; }

        public static ResultLastBillImageData Create(ResponseLastBillImage data)
        {
            if (data == null)
                return null;

            return new ResultLastBillImageData()
            {
                BillIdentifier = data.BillIdentifier,
                PaymentDeadLine = data.PaymentDeadLine.HasValue ? data.PaymentDeadLine?.ToPersianDate() : null,
                PaymentIdentifier = data.PaymentIdentifier,
                Extension = data.Ext,
                Document = data.Document,
                CompanyName = data.CompanyName

            };
        }

    }
}
