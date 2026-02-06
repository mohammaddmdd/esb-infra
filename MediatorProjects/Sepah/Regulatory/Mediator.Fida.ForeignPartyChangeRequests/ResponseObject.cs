using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Fida.ForeignPartyChangeRequests
{
    public class ResponseObject
    {
        public long Status { get; set; }
        public string ResponseDescription { get; set; }
        public DateTime ResponseDate { get; set; }
    }
    public class ResponseMessage
    {
        public string Message { get; set; }
    }
}
