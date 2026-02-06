using Mediator.Dgt.PodDgt.SetInvoiceCheque.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.SetInvoiceCheque.Models.ResultModels
{
    public class ResultInvoice
    {
        public long? Id { get; set; }

        public decimal? PayableAmount { get; set; }

        public string BillNumber { get; set; }

        public string UniqueNumber { get; set; }

        public string Description { get; set; }

        public ResultBusiness Business { get; set; }

        public ResultUser User { get; set; }

        public static ResultInvoice Create(ResponseInvoice data)
        {
            if (data == null)
                return null;

            return new ResultInvoice()
            {
                Id = data.Id,
                BillNumber = data.BillNumber,
                Description = data.Description,
                PayableAmount = data.PayableAmount,
                UniqueNumber = data.UniqueNumber,
                Business = ResultBusiness.Create(data.Business),
                User = ResultUser.Create(data.UserSrv)
            };
        }
    }
}