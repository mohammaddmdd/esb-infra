using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTS.Contracts.TransferCardToCards
{
    public class TransferCardFilter
    {
        public string RequestId { get; set; }
        public string TransactionId { get; set; }
        public string ApprovalCode { get; set; }
        public bool CheckSuccessStatus { get; set; }
        public List<int> TransactionTypes { get; set; } = new List<int>();
    }
}
