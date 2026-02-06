using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Endpoint;

namespace ServiceBus.ApiGateway.Business.Endpoint
{

    public abstract class EndpointManager
    {
        protected EndpointManager(ApiManagerKey apiManagerKey)
        {
            ApiManagerKey = apiManagerKey;
        }

        public ApiManagerKey ApiManagerKey { get; }
        public abstract ModuleEndpointInfo GetEndpointUrl();
    }
}