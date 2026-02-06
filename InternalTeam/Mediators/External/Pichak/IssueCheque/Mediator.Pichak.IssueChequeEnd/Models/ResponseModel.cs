using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.IssueChequeEnd.Models
{
    public class ResponseModel 
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string BankCode { get; set; }
        public string SayadId { get; set; }
        public string RequestTraceId { get; set; }
    }
}
