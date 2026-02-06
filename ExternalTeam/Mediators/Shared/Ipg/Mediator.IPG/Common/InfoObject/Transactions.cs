using System;

namespace Fanap.IPG.Common
{
    public class Transactions
    {
        public int ReferenceNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public Int64? InvoiceUID { get; set; }
        public int? TransKind { get; set; }
        public bool? IsSuccess { get; set; }
        public string CardNumber { get; set; }
        public string Data { get; set; }
        public int SeqCounter { get; set; }
        public decimal Amount { get; set; }
        public string ClientIP { get; set; }
        public int? Result { get; set; }
        public int? MTerminalTyp { get; set; }
        public int? TermID { get; set; }
        
    }
}
