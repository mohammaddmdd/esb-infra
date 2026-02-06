using System;

namespace Mediator.Shaparak.CardTransferSyncEnd.Models
{
    public class InputRequest
    {
        public DateTime? TransDate { get; set; }
        public int RsCode { get; set; }
        public long? RefNumber { get; set; }
        public int? SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string TrackingNumber { get; set; }
        public long? Amount { get; set; }
    }
}
