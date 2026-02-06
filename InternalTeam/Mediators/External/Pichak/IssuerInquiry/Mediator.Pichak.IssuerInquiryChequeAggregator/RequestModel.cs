using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.IssuerInquiryChequeAggregator
{
    public class RequestModel
    {
        public string NationalId { get; set; }
        public string SayadId { get; set; }
        public string BankCode { get; set; }
    }
}
