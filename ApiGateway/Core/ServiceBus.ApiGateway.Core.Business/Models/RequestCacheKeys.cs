using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class RequestCacheKeys
    {
        public RequestcacheKeyItem ClientKeys { get; set; }
        public RequestcacheKeyItem EsbKeys { get; set; }
    }

    public class RequestcacheKeyItem
    {
        public UseCache UseCache { get; set; }
        public string ExpireTime { get; set; }
        public string Key { get; set; }
        public string AcceptResponse { get; set; }
    }
}
