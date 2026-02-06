using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class SatnaB2BTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string MoneySourceAccount { get; set; }
        public string Amount { get; set; }
        public string DestBankCode { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string TransactionCode { get; set; }
        public string Branch { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public bool? IsNewSatna { get; set; }
    }
}
