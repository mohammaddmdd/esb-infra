using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.MerchantReport
{
    public class GetCommissionResponse
    {
        public string ReferenceNumber { get; set; }
        public string SeqCounter { get; set; }
        public string TransactionDate { get; set; }
        public string TotalFee { get; set; }
        public string TotalAmount { get; set; }
        public string Amount { get; set; }
        public string CardNumber { get; set; }
        public string TerminalType { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string TerminalID { get; set; }
        public string SettleDate { get; set; }
        public string CardHash { get; set; }
        public string BillID { get; set; }
        public string PayID { get; set; }
        public string RsCode { get; set; }
        public int ID { get; set; }
        public Boolean Enabled { get; set; }
        public string PIDN { get; set; }
        public Boolean TrxState{ get; set; }
        public string ShaparakSettleDate{ get; set; }

        


    }

    public class GetCommissionResponseWithShaparak : GetCommissionResponse
    {
        public string ShaparakResStatus { get; set; }
    }

}
