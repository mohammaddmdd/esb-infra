using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.MerchantReport
{
    public class GetInvoiceByDateResponse
    {
            public long UnqReferenceNumber{ get;set;}//", typeof(long));
            public long ReferenceNumber{ get;set;}//", typeof(long));
            public string CardNumber{ get;set;}//", typeof(string));
            public int SeqCounter{ get;set;}//", typeof(int));
            public DateTime TransactionDate{ get;set;}//", typeof(DateTime));
            public long InvoiceUID{ get;set;}//", typeof(long));
            public string InvoiceNumber{ get;set;}//", typeof(string));
            public string InvoiceDate{ get;set;}//", typeof(string));
            public Decimal Amount{ get;set;}//", typeof(decimal));
            public int TerminalID{ get;set;}//", typeof(int));
            public Boolean? IsSuccess{ get;set;}//", typeof(bool));
            public int ID{ get;set;}//", typeof(int));
            public int? Action{ get;set;}//", typeof(int));
            public int? VerificationState{ get;set;}//", typeof(int));
            public string CardHash{ get;set;}//", typeof(string));
            public Boolean Enabled{ get;set;}//", typeof(bool));
    }
}
