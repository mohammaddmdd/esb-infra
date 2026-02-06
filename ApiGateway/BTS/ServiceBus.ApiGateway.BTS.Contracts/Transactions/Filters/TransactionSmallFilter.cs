using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters
{
    [Serializable]
    public class TransactionSmallFilter
    {
        public string TransactionId { get; set; }
        public string UID { get; set; }
        public string RequestId { get; set; }
        public string TransactionKind { get; set; }
        public bool BypassTrxDate { get; set; } = false;

    }
}
