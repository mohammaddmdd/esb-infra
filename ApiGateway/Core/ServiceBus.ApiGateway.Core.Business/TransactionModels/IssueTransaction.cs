using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class IssueTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public int ClientId { get; set; }
        public long Amount { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string TransactionCode { get; set; }
        public string SrcAccNo { get; set; }
        public string DestAccList { get; set; }
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string DocNumber { get; set; }
        public List<IssueTransactionDetail> IssueTransactionDetails { get; set; }
        public string Branch { get; set; }
        public string TransferType { get; set; }
    }
}
