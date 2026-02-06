using System;
using System.Collections.Generic;
using System.Text;

namespace PodActiveMQ
{
    public class RequestHeaders
    {
        public IList<string> apiToken { get; set; }
    }

    public class RequestFifthWrapper
    {
        public string content { get; set; }
        public IList<string> mobileNumbers { get; set; }
        public string scheduler { get; set; }
    }

    public class RequestFourthWrapper
    {
        public RequestFifthWrapper content { get; set; }
        public int smsTypeId { get; set; }
    }

    public class RequestThirdWrapper
    {
        public string uri { get; set; }
        public string method { get; set; }
        public RequestHeaders headers { get; set; }
        public string body { get; set; }
    }

    public class RequestSecondWrapper
    {
        public string peerName { get; set; }
        public string content { get; set; }
        public long ttl { get; set; }
    }

    public class RequestFirstWrapper
    {
        public int type { get; set; } = 3;
        public string content { get; set; }
    }

}
