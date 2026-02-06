using System;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Models.SubModels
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
    }
}
