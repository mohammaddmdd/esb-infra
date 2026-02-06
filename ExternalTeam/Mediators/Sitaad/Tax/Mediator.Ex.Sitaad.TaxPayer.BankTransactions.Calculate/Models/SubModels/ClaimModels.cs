using System;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models.SubModels
{
    public class TaxRequestClaim
    {
        public string RequestId { get; set; }

        public long? PackageId { get; set; }

        public DateTime? RequestDateTime { get; set; }

        public long? TaxRequestId { get; set; }

        public long? PackageDetailId { get; set; }

        public string NationalId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public int? PageSize { get; set; }

        public int? PageIndex { get; set; }

        public string ReferenceNumber { get; set; }

        public static TaxRequestClaim Set(TaxRequestClaim taxRequestClaim)
        {
            return new TaxRequestClaim 
            {
                FromDate = taxRequestClaim.FromDate,
                NationalId = taxRequestClaim.NationalId,
                PackageDetailId = taxRequestClaim.PackageDetailId,
                PackageId = taxRequestClaim.PackageId,
                RequestDateTime = taxRequestClaim.RequestDateTime,
                PageIndex = taxRequestClaim.PageIndex,
                PageSize = taxRequestClaim.PageSize,
                RequestId = taxRequestClaim.RequestId,
                TaxRequestId = taxRequestClaim.TaxRequestId,
                ToDate = taxRequestClaim.ToDate,
                ReferenceNumber = taxRequestClaim.ReferenceNumber
            };
        }
    }
}
