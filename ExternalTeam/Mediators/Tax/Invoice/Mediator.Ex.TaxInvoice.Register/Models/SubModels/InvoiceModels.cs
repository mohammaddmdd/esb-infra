using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class ResultInvoice
    {
        public string InvoiceId { get; set; }
     
        public bool? HasError { get; set; }

        public long? ItemsCount { get; set; }

        public long? TotalInvoicePrice { get; set; }
        
        public string ReferenceNumber { get; set; }

        public string TaxId { get; set; }

        public string IrTaxId { get; set; }

        public string InvoiceTime { get; set; }

        public long? InvoiceSubject { get; set; }

        public long? InvoicePattern { get; set; }

        public string Inno { get; set; }

        public long? InvoiceType { get; set; }

        public string PaymentId { get; set; }

        public List<ResultDetail> Details { get; set; }

        public ResultTaxInquiryResult TaxInquiryResult { get; set; }

        public static ResultInvoice Set(Response model)
        {
            if (model is null) return null;

            return new ResultInvoice
            {
                HasError=model.HasError,
                Details = model.Details?.Select(ResultDetail.Set).ToList(),
                Inno = model.Inno,
                InvoiceId = model.InvoiceId,
                InvoicePattern = model.InvoicePattern,
                InvoiceType = model.InvoiceType,
                InvoiceSubject = model.InvoiceSubject,
                InvoiceTime = model.InvoiceTime,
                IrTaxId = model.IrTaxId,
                ItemsCount = model.ItemsCount,
                PaymentId = model.PaymentId,
                ReferenceNumber = model.ReferenceNumber,
                TaxId = model.TaxId,
                TaxInquiryResult = ResultTaxInquiryResult.Set(model.TaxInquiryResult),
                TotalInvoicePrice = model.TotalInvoicePrice
            };
        }
    }
}
