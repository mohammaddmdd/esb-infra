using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.Report
{
    public class EsbBillReportModel
    {
        public string BillCompany { get; set; }
        public int OrganizationType { get; set; }
        public string FileNumber { get; set; }
        public long PaymentId { get; set; }
        public long BillId { get; set; }
        public long Amount { get; set; }
        public int RsCode { get; set; }
        public string TransactionDate { get; set; }
        public string TerminalTypeName { get; set; }
        public int TerminalType { get; set; }
        public long RRN { get; set; }
        public long SAN { get; set; }
        public string CardNumber_AccountNumber { get; set; }
    }

}
