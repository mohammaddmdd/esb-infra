using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.InquirayPayawithTransactionIdEnd
{

    public class Rootobject
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string Count { get; set; }
        public Resultdata[] ResultData { get; set; }
    }

    public class Resultdata
    {
 
        public string TransactionNumber { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public long Amount { get; set; }
        public string BankName { get; set; }
        public string State { get; set; }
        public int BranchId { get; set; }
    }

}


