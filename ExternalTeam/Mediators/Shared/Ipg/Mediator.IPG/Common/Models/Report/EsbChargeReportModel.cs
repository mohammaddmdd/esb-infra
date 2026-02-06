using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.Report
{

    public class EsbChargeReportModel
    {
        public string ChargeAmount { get; set; }
        public string MobileNumber { get; set; }
        public int ChargeProduct { get; set; }
        public int RsCode { get; set; }
        public string TransactionDate { get; set; }
        public string TerminalTypeName { get; set; }
        public object TerminalType { get; set; }
        public long RRN { get; set; }
        public long SAN { get; set; }
        public string CardNumber { get; set; }
    }


}

