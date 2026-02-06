using System.Collections.Generic;

namespace Mediator.Ex.Bi.GetTransactionsByNid.Order.Models
{
    public class InputRequest
    {
        public string NationalCode { get; set; }

        public string RequestId { get; set; }

        public string ReferenceNumber { get; set; }

        public string PersonType { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public int? PageSize { get; set; }

        public int? PageIndex { get; set; }

        public List<TransactionByNidPage> PageDetails { get; set; }
    }

    public class TransactionByNidPage
    {
        public int? PageSize { get; set; }

        public int? PageIndex { get; set; }
    }
}
