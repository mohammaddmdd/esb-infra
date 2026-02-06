using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class CreateToGrantLoanTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public int CustomerNumber { get; set; }
        public string LoanTypeCode { get; set; }
        public long Amount { get; set; }
        public long GrantAmount { get; set; }
        public string ManualId { get; set; }
        public string GrantDepositNumber { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
    }
}
