using System.Collections.Generic;

namespace Mediator.In.Bi.InquiryArmedForcesPlansScore.Models
{
    public class ResponseModel
    {
        public List<Report> Report { get; set; } = new List<Report>();
    }
    public class Report
    {
        public string LAST_DEPOSIT_STATUS_ID { get; set; }
        public string LAST_DEPOSIT_STATUS { get; set; }
        public string PERCENT { get; set; }
        public string WAITING_TERM { get; set; }
        public string LOAN_TYPE { get; set; }
        public string LOAN_NAME { get; set; }
        public string FROM_DATE { get; set; }
        public string TO_DATE { get; set; }
        public string LOAN_RATE { get; set; }
        public string RETURN_TERM { get; set; }
        public string TRANSFER_SCORE { get; set; }
        public string SCORE { get; set; }
        public string MAX_LOAN_AMOUNT { get; set; }
        public string AMOUNT_CALCULATED { get; set; }
        public string ERROR_CODE { get; set; }
        public string ERROR_DESC { get; set; }
        public string STANDARD_SCORE { get; set; }
        public string IS_EDITABLE { get; set; }
        public string TOTAL_SCORE { get; set; }
        public string Is_Checked_branch { get; set; }
    }
}
