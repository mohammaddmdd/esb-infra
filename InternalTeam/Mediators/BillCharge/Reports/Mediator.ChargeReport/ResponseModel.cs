using System.Collections.Generic;

namespace Mediator.ChargeReport
{
    public class Report
    {
        public string CHARGE_AMOUNT { get; set; }
        public string CHARGE_COUNT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string CHARG_PRODUCT { get; set; }
        public string CHARGECOMPANYCHARGECOMPANY { get; set; }
        public string BILLCOMPANY_ { get; set; }
        public string ORGANIZATION_TYPE { get; set; }
        public string FILE_NUMBER { get; set; }
        public string PAYMENT_ID { get; set; }
        public string BILL_ID { get; set; }
        public string AMOUNT { get; set; }
        public string RS_CODE { get; set; }
        public string TRAN_TYPE { get; set; }
        public string RECEIVEDDT { get; set; }
        public string TERMINAL_TYPE_NAME { get; set; }
        public string TERMINALTYPE { get; set; }
        public string RRN { get; set; }
        public string SAN { get; set; }
        public string CARDNUMBER { get; set; }
        public string BILLPRODUCT { get; set; }
    }

    public class ResponseModel
    {
        public IEnumerable<Report> Report { get; set; }
    }
}
