using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.IPG.TransferCardToCard.ShaparakStart
{
    public class Response
    {
        public string TrackingNumber { get; set; }
        public string RegistrationDate { get; set; }
        public string TransactionDate { get; set; }
        public int Stan { get; set; }
        public decimal Amount { get; set; }
        public string RRN { get; set; }
        public string AdditionalResponseData { get; set; }
        public int Status { get; set; }
        public List<Errors> Errors { get; set; }
    }
    public class Errors
    {
        public int ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public string ReferenceName { get; set; }
        public string OriginalValue { get; set; }
        public string ExtraData { get; set; }
    }
}
