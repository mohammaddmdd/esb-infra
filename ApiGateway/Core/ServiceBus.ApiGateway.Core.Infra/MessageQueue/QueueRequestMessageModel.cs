using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Infra.MessageQueue
{
    public class QueueRequestMessageModel
    {
        public object Body { get; set; }
      //  public string ClientIp { get; set; }
      //  public string ApiKey { get; set; }
        public string Route { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string Method { get; set; }
        public string CoRelationId { get; set; } // from nms Properties 
        public object Claim { get; set; }

    }
    // content-type header 
    // singnature 
    // accept-version 

    public class Header
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
