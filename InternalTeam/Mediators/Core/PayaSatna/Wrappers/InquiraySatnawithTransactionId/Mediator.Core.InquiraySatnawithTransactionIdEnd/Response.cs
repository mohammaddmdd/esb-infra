using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.InquiraySatnawithTransactionIdEnd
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
        public string SenderReturnDepositNumber { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string SenderName { get; set; }
        public string SenderLastName { get; set; }
        public decimal Cost { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestBankName { get; set; }
        public string DestBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string UserName { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
    }

}
