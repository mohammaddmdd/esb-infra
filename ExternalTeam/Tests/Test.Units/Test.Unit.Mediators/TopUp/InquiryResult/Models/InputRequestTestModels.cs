using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System.Collections.Generic;
using System.Net;

namespace Test.Unit.Mediators.TopUp.InquiryResult.Models
{
    public class InputRequestTest
    {
        public int Company { get; set; }

    }
    public class QueueInputRequestTest
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }
        public List<Header> Headers { get; set; }
    }
}
