using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Edgham.Ghavamin.InstallmentPayment.Models
{
    public class IssueDocumentResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
    }
}
