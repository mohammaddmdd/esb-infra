using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands
{
    [Serializable]
    public class ReverseTransactionCommand
    {
        public string TransactionId { get; set; }
        public string UID { get; set; }
        public string RequestId { get; set; }
        public string Token { get; set; }
        public bool ForceReverse { get; set; }
    }
}
