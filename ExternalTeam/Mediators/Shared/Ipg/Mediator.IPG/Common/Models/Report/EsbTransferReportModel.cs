using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.Report
{

    public class EsbTransferReportModel
    {
        public string Amount { get; set; }
        public string DestinationCardNumber { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string DestinationDescription { get; set; }
        public string DestinationCardNumberHolderName { get; set; }
        public string DestinationAccountNumberHolderName { get; set; }
        public string ReferenceNumber { get; set; }
        public string SequenceNumber { get; set; }
        public string SourceCartNumber { get; set; }
        public string SourceDescription { get; set; }
        public string TerminalType { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public bool IsSuccess { get; set; }

    }
}
