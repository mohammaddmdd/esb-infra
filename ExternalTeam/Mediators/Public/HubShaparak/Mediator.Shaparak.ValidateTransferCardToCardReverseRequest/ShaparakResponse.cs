using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Shaparak.ValidateTransferCardToCardReverseRequest
{
    public class ShaparakResponse
    {
        public string trackingNumber { get; set; }
        public int amount { get; set; }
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
