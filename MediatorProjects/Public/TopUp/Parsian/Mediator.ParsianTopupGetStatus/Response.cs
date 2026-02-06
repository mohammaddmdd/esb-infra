using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ParsianTopupGetStatus
{
    public class Response
    {
        public long TransactionId { get; set; }
        public string TransactionStatusDesc { get; set; }
        public int TransactionStatusCode { get; set; }

    }

}
