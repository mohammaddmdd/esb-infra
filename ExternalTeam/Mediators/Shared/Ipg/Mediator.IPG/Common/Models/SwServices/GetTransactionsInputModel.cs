using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.SwServices
{
    public class GetTransactionsInputModel
    {
        public int DetailLevel { get; set; }
        public string MerchantID { get; set; }
        public string TerminalID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public string BankBin { get; set; }
        public string CardNumber { get; set; }
        public int TerminalType { get; set; }
        public int Action { get; set; }
        public string TimeStamp { get; set; }
    }
}
