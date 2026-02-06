using System;
using System.Collections.Generic;
using System.Text;

namespace PodActiveMQ
{
    public class Content
    {
        public string messageId { get; set; }
        public string description { get; set; }
    }

    public class ResponseHeaders
    {
        public IList<string> price { get; set; }
    }

    public class ResponseThirdWrapper
    {
        public bool hasError { get; set; }
        public object errorDescription { get; set; }
        public int errorCode { get; set; }
        public Content content { get; set; }
        public int totalCount { get; set; }
        public object lastUpdated { get; set; }
        public double price { get; set; }
    }

    public class ResponseSecondWrapper
    {
        public ResponseHeaders headers { get; set; }
        public string body { get; set; }
        public int statusCode { get; set; }
    }

    public class ResponseFirsWrapper
    {
        public long id { get; set; }
        public long senderId { get; set; }
        public int type { get; set; }
        public string content { get; set; }
    }
}
