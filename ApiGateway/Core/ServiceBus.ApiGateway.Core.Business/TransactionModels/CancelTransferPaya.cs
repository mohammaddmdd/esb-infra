using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class CancelTransferPayaTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string EndToEndId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
    }
}
