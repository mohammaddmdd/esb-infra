using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.MerchantReport
{
    public class BillPursuitByDateResponse
    {
            public long ReferenceNumber{ get;set;}
            public string CardNumber{ get;set;}
            public int SeqCounter{ get;set;}
            public DateTime TransactionDate{ get;set;}
            public long? InvoiceUID{ get;set;}
            public string BillIdentification{ get;set;}
            public string PaymentIdentification{ get;set;}
            public decimal Amount{ get;set;}
            public int TerminalID{ get;set;}
            public Boolean? IsSuccess{ get;set;}
            public int ID{ get;set;}
            public string CardHash{ get;set;}
            public int? VerificationState{ get;set;}
            public string Billorganization{ get;set;}
            public Boolean SuccessReverse{ get;set;}
            public Boolean Enabled{ get;set;}


    }
}
