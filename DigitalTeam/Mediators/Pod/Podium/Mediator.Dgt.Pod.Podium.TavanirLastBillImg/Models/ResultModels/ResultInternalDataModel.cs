using Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResultModels
{
    public class ResultInternalData
    {

        public long? BillIdentifier { get; set; }

        public long? PaymentIdentifier { get; set; }

        public string Extension { get; set; }

        public DateTime? PaymentDeadLine { get; set; }

        public string Document { get; set; } //base64

        public string CompanyName { get; set; }

        public static ResultInternalData Create(ResponseData data)
        {
            if (data == null)
                return null;

            return new ResultInternalData()
            {

                PaymentDeadLine = data.PaymentDeadLine,
                PaymentIdentifier = data.PaymentIdentifier,
                BillIdentifier = data.BillIdentifier,
                CompanyName = data.CompanyName,
                Document = data.Document,
                Extension = data.Ext
            };
        }

    }
}
