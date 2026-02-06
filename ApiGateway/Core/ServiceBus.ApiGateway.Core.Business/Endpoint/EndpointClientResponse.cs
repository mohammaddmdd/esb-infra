using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Endpoint
{
    public class EndpointClientResponse
    {
        public object Response { get; set; }
        public string EndpointRequest { get; set; }
        public string EndpointResponse { get; set; }
    }
}