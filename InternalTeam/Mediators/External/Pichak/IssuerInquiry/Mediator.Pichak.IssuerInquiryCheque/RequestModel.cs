using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.IssuerInquiryCheque
{
    public class RequestModel
    {
        public string Message { get; set; }
        public string RsCode { get; set; }
        public bool IsSuccess{ get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public string Shahab { get; set; }
        public string NationalId { get; set; }
        public string CustomerType { get; set; }
    }
    public enum Type
    {
        RealCustomer=1,
        LegalCustomer=2,
        ForeignRealCustomer=3,
        ForeignLegalCustomer=4
    }
}
