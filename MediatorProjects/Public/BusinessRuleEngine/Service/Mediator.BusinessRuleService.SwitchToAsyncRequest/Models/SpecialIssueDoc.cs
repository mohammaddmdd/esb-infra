using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.BusinessRuleService.SwitchToAsyncRequest.Models
{
    public class SpecialIssueDoc
    {
        public string TransactionID { get; set; }
        public string PersonnelCode { get; set; }
        public string TransferBillNumber { get; set; }
        public string TransactionChannel { get; set; }
        public string TerminalCode { get; set; }

        public List<DocumentItem> DocumentItem { get; set; }
    }

    public class DocumentItem
    {
        public bool IsDeptor { get; set; }
        public bool IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string IsoCode { get; set; }
        public string GateType { get; set; }
        public string SequenceCounter { get; set; }
        public string RRN { get; set; }
        public string AcquireBankId { get; set; }
        public string ItemSOC { get; set; }

    }
}
