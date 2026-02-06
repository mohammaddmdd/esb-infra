using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResultModels
{
    public class ResultInvoice
    {
        public long? Id { get; set; }

        public decimal? PayableAmount { get; set; }

        public string UniqueNumber { get; set; }

        public string Description { get; set; }

        public ResultUser User { get; set; }

        public ResultBusiness Business { get; set; }

        public List<ResultInvoice> SubInvoices { get; set; }

        public string BillNumber { get; set; }

        public static ResultInvoice Create(ResponseInvoice data)
        {
            if (data == null)
                return null;

            return new ResultInvoice()
            {
                Id = data.Id,
                Description = data.Description,
                PayableAmount = data.PayableAmount,
                UniqueNumber = data.UniqueNumber,
                BillNumber = data.BillNumber,
                Business = ResultBusiness.Create(data.Business),
                User = ResultUser.Create(data.UserSrv),
                SubInvoices = data.SubInvoices?.Select(Create).ToList()
            };
        }
    }
}