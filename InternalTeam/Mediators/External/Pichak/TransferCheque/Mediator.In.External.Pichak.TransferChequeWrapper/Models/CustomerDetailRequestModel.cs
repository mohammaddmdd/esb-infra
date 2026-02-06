using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.External.Pichak.TransferChequeWrapper.Models
{
    class CustomerDetail
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public CustomerType CustomerType { get; set; }
        public string Shahab { get; set; }
        public string NationalCode { get; set; }
        public string UniversalId { get; set; }
    }
    public enum CustomerType
    {
        RealCustomer = 1,
        LegalCustomer,
        ForeignRealCustomer,
        ForeignLegalCustomer
    }
}
