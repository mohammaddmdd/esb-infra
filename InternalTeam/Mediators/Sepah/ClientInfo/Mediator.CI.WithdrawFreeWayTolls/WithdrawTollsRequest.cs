using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.CI.WithdrawFreeWayTolls
{
    public class WithdrawTollsRequest
    {
        public string TransactionId { get; set; }
        public string DestinationIBAN { get; set; }
        public string OptionalDescription { get; set; }
        public string SourceCardNumber { get; set; }
        public string TransactionAmount { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public string SequenceNumber { get; set; }
    }
}
