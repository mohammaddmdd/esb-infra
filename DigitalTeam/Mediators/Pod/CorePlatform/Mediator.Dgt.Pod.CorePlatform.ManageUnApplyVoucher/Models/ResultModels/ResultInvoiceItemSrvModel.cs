using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResultModels
{
    public class ResultInvoiceItemSrv
    {
        public long? Id { get; set; }

        public decimal? Amount { get; set; }

        public string Description { get; set; }

        public long? Quantity { get; set; }

        public decimal? Discount { get; set; }

        public List<ResultVoucherUsageSrv> VoucherUsage { get; set; }

        public decimal? VoucherAmount { get; set; }

        public static ResultInvoiceItemSrv Create(ResponseInvoiceItemSrv data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultInvoiceItemSrv()
            {
                Id = data.Id,
                Amount = data.Amount,
                Description = data.Description,
                Quantity = data.Quantity,
                Discount = data.Discount,
                VoucherUsage = data?.VoucherUsageSrvs?.Select(x => ResultVoucherUsageSrv.Create(x, logger)).ToList(),
                VoucherAmount = data.VoucherAmount
            };
        }
    }
}
