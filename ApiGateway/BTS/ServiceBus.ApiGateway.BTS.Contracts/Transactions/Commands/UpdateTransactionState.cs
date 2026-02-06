using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands
{
    public class UpdateTransactionState
    {
        public string TransactionKindStep { get; set; }
        public string TransactionKindReversed { get; set; }
        public string ReversedObject { get; set; }
        public string RequestId { get; set; }
        public string TransactionId { get; set; }
        public TransactionState? State { get; set; }
    }
}
