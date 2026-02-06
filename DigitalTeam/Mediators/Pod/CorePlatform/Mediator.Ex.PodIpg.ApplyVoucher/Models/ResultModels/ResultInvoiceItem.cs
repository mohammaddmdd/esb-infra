using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultInvoiceItem
    {
        public long? Id { get; set; }

        public ResultProduct Product { get; set; }

        public ResultProductShort ProductShort { get; set; }

        public decimal? Amount { get; set; }

        public string Description { get; set; }

        public decimal? Quantity { get; set; }

        public decimal? Discount { get; set; }

        public List<ResultVoucherUsage> VoucherUsages { get; set; }

        internal static List<ResultInvoiceItem> Create(List<ResponseInvoiceItemSrv> data, ILogger logger)
        {
            if (data == null)
                return null;

            var results = data.Select(s => new ResultInvoiceItem
            {
                Id = s.Id,
                Amount = s.Amount,
                Description = s.Description,
                Quantity = s.Quantity,
                ProductShort = ResultProductShort.Create(s.ProductShort),
                Discount = s.Discount,
                Product = ResultProduct.Create(s.Product, logger),
                VoucherUsages = ResultVoucherUsage.Create(s.VoucherUsageSrvs, logger)
            }).ToList();
            return results;
        }
    }
}
