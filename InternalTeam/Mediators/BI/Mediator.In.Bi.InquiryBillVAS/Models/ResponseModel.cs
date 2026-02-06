using System.Collections.Generic;

namespace Mediator.In.Bi.InquiryBillVAS.Models
{
    public class ResponseModel
    {
        public List<Report> Report { get; set; } = new List<Report>();
    }
    public class Report
    {
        public string COMPANYCODE { get; set; }
        public string NAME { get; set; }
        public string ORGANIZATIONTYPE { get; set; }
        public string PERIOD { get; set; }
        public string PAYMENTID { get; set; }
        public string BILLID { get; set; }
        public string BILLAMOUNT { get; set; }
        public string RESULT { get; set; }
        public string DATETIME { get; set; }
        public string TERMINALTYPE { get; set; }
        public string RRN { get; set; }
        public string SAB { get; set; }
        public string PAN { get; set; }
        public string TERMINAL_ID { get; set; }
    }
}
