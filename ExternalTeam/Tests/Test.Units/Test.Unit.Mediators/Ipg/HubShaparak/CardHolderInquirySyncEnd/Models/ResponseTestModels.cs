using System;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Models
{
    public class ResponseTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ResultData { get; set; }
        public string RefNumber { get; set; }
        public int? SeqNumber { get; set; }
        public DateTime? TransDate { get; set; }
        public long? Amount { get; set; }
        public string TrackingNumber { get; set; }
    }
}
