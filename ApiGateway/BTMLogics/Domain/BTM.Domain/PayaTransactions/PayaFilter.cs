using System;
using System.Collections.Generic;

namespace BTM.Domain.PayaTransactions
{
    public class PayaFilter
    {
        //todo: remove => public TransactionDTO Transaction { get; set; }
        public string RequestId { get; set; }
        public List<string> TrackingNumbers { get; set; }
        public List<string> SourceIbans { get; set; }
        public List<string> EndToEndIds { get; set; }
        public List<string> ReferenceNumbers { get; set; }
        public List<string> DestinationIbans { get; set; }
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public DateTime? FromRegistrationDate { get; set; }
        public DateTime? ToRegistrationDate { get; set; }
        public DateTime? FromTransferDate { get; set; }
        public DateTime? ToTransferDate { get; set; }
        public string TransferType { get; set; }
        public bool BypassTrxDate { get; set; } = false;
    }
}
