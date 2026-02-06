using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTM.Domain.CancelTransferPayaTransactions
{
    public class CancelTransferPayaTransaction : BaseTransactionModel
    {
        public string TransactionId { get; set; }
        public string EndToEndId { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
    }
}
