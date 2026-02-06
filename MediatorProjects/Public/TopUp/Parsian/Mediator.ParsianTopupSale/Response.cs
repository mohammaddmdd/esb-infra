using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ParsianTopupSale
{
    public class Response
    {
        public long TransactionId { get; set; }
        public string StatusDesc { get; set; }
        public int StatusCode { get; set; }
        public string ReferenceId { get; set; }

    }

}
