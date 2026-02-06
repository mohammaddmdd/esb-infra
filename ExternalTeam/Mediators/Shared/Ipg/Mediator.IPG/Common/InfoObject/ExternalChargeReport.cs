using System;

namespace Fanap.IPG.Common
{
    public class ExternalChargeReport
    {
        public Transactions Transaction { get; set; }


        public string CardNumber { get; set; }

        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string RedirectAddress { get; set; }
        public Int64? InvoiceUID { get; set; }
        public decimal? Amount { get; set; }
        public int ID { get; set; }
        public string CardSerial { get; set; }
        
        public Int64? ReferenceNumber { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int? SeqCounter { get; set; }
        public string CardPin { get; set; }
        public DateTime ActionDate { get; set; }


        public bool? IsSuccess { get; set; } 
        



        public bool? IsVerified { get; set; }
        public bool? IsChecked { get; set; }
        public bool? IsReversed { get; set; }
        public bool? IsSuccessPayment { get; set; }
        public int? ChargeStatus { get; set; }
        


    }
}
