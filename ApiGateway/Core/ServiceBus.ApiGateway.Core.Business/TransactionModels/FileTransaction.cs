using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class FileTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string FileUniqueIdentifier { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string SenderDepositNumber { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string TransactionCode { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
    }
}
