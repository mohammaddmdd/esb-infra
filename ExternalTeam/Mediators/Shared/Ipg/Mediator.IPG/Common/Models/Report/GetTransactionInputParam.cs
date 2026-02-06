using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.Report
{
    public class GetTransactionByRefIdAndDateInputParam
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ShaparakReferenceNumber { get; set; }
        public string TerminalCode { get; set; }
        public string MerchantCode { get; set; }
    }
}
