using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Shaparak.ValidateTransferCardToCardRequest
{
    public class ShaparakResponse
    {
        public string trackingNumber { get; set; }
        public long registrationDate { get; set; }
        public long transactionDate { get; set; }
        public int stan { get; set; }
        public int amount { get; set; }
        public string rrn { get; set; }
        public string additionalResponseData { get; set; }
        public int status { get; set; }
        public List<Errors> errors { get; set; }
    }
    public class Errors
    {
        public int? errorCode { get; set; }
        public string errorDescription { get; set; }
        public string referenceName { get; set; }
        public string originalValue { get; set; }
        public string extraData { get; set; }
    }
}
