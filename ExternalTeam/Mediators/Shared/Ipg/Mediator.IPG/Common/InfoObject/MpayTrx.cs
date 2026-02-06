using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fanap.IPG.Common.InfoObject
{
    public class MpayTrx
    {
        public int ReferenceNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public int? TransKind { get; set; }
        public bool? IsSuccess { get; set; }
        public string CardNumber { get; set; }
        public int SeqCounter { get; set; }
        public decimal Amount { get; set; }
        public string ClientIP { get; set; }
        public int? Result { get; set; }
        public int? MTerminalTyp { get; set; }
        public int? TermID { get; set; }
    }
}
