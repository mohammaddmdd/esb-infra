using System;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class CancelTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public short RetryCount { get; set; }
    }
}
