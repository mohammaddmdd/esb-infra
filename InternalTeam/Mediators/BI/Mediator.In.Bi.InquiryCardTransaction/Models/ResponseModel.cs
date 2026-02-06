using System.Collections.Generic;

namespace Mediator.In.Bi.InquiryCardTransaction.Models
{
    public class ResponseModel
    {
        public List<Report> Report { get; set; } = new List<Report>();
    }
    public class Report
    {
        public string TRANSACTION_DATE { get; set; }
        public string TRANSACTION_TIME { get; set; }
        public string CARD_NUMBER { get; set; }
        public string TRANSACTION_TYPE_NAME { get; set; }
        public string AMOUNT { get; set; }
        public string BANK_ACQ_NAME { get; set; }
        public string SECOUND_CARD_NUMBER { get; set; }
        public string TERMINAL_ID { get; set; }
        public string SRC_TRNSEQCNTR { get; set; }
        public string NETWORK_REF_ID { get; set; }
        public string RESULT_NAME { get; set; }
        
    }
}
