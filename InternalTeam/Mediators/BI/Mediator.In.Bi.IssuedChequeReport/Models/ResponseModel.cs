using System.Collections.Generic;

namespace Mediator.In.Bi.IssuedChequeReport.Models
{
    public class ResponseModel
    {
        public List<Report> Report { get; set; } = new List<Report>();
    }
    public class Report
    {
        public string CHEQUENUMBER { get; set; }
        public string SAYADSERIALNUMBER { get; set; }
        public string CHEQUEAMOUNT { get; set; }
        public string CHEQUEDATE { get; set; }
        public string CURRENCYNAME { get; set; }
        public string OWNERBANKNAME { get; set; }
        public string OWNERBRANCHNAME { get; set; }
        public string OWNERBRANCHCODE { get; set; }
        public string ACQUIREBANKNAME { get; set; }
        public string ACQUIREBRANCHNAME { get; set; }
        public string ACQUIREBRANCHCODE { get; set; }
        public string CHEQUESTATE { get; set; }
        public string CHEQUEDEPOSITDATE { get; set; }
        public string OWNERDEPOSITNUMBER { get; set; }
    }
}