using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BillCharge.TransactionReport
{
    public class ResponseModel
    {
        public string Error { get; set; }
        public string PAN { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string TerminalType { get; set; }
        public string RequestDate { get; set; }
        public string RequestTime { get; set; }
        public string Product { get; set; }
        public string Type { get; set; }
        public string RsCode { get; set; }
        public string Amount { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string FileNumber { get; set; }
        public string Period { get; set; }
        public string OrganizationType { get; set; }
        public string CompanyCode { get; set; }
        public string ChargeCount { get; set; }
        public string ChargeAmt { get; set; }
        public string ProductItems  { get; set; }
        public string Guid { get; set; }
        public string PhoneNum { get; set; }
    }
}
