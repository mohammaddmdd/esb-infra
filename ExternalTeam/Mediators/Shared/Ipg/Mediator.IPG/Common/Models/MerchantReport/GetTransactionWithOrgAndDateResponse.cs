using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.MerchantReport
{
    public class GetTransactionWithOrgAndDateResponse
    {
        public int ID { get; set; }
        public string SeqCounter { get; set; }
        public string ReferenceNumber { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        public string TransactionDate { get; set; }
        public string SettleDate { get; set; }
        public long? TerminalID { get; set; }
        public long? Amount { get; set; }
        public string CardNumber { get; set; }
        public string MerchantId { get; set; }
        public int TerminalType { get; set; }
        public long? OrganizationCode { get; set; }
        public string OrganizationName { get; set; }
        public bool? TerminalStatus { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceNumber { get; set; }
        public string CardPanHash { get; set; }

        public Boolean TrxState { get; set; }
        public string     ShaparakSettleDate { get; set; }
    }
}
