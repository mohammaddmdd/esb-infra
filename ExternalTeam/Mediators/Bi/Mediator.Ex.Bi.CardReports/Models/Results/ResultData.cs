using Mediator.Ex.Bi.CardReports.Models.Responses;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.Bi.CardReports.Models.Results
{
    public class ResultData
    {
        [Description("مبلغ انتقال وجه")]
        public string Amount { get; set; }

        [Description("شماره ارجاع")]
        public string ReferenceNumber { get; set; }

        [Description("شماره پیگیری")]
        public string SequenceNumber { get; set; }

        [Description("تاریخ تراکنش")]
        public string TransactionDate { get; set; }

        [Description("نام نوع تراکنش")]
        public string TransactionType { get; set; }

        [Description("نام نوع ترمینال	")]
        public string TerminalType { get; set; }

        [Description("موفق/ ناموفق")]
        public string IsSuccess { get; set; }
    }
}
