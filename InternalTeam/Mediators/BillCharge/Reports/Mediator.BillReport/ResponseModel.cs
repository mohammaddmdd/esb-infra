using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BillReport
{
    public class Report
    {      
        public string CARDNUM_ACCOUNTNUM { get; set; }
        public string ACCOUNT_NUMBER { get; set; }
        public string SAN { get; set; }
        public string RRN { get; set; }
        public string TERMINAL_TYPE { get; set; }
        public string TERMINAL_TYPE_NAME { get; set; }
        public string RECEIVEDDT { get; set; }
        public string TRAN_TYPE { get; set; }
        public string RS_CODE { get; set; }
        public string AMOUNT { get; set; }
        public string BILL_ID { get; set; }
        public string PAYMENT_ID { get; set; }                     
        public string FILE_NUMBER { get; set; }
        public string PERIOD { get; set; }
        public string ORGANIZATION_TYPE { get; set; }
        public string BILLCOMPANY { get; set; }       
    }

    public class ResponseModel
    {
        public IEnumerable<Report> Report { get; set; }
    }
}
