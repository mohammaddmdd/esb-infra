using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;


namespace ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models
{
    public class ExceptionHandlerResponse
    {
        public string Body { get; set; }
        public string ContentType { get; set; }
        public Dictionary<string,string> Headers { get; set; } = new Dictionary<string, string>();
        public HttpStatusCode HttpStatusCode { get; set; }
    }
}
