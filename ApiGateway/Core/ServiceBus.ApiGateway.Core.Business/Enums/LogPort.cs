using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum MediatorLogPort
    {        
        HttpRequestBody=2,
        HttpResponseBody=3,
        EndPointResponse=4,
        HttpRequestUrl=5,
        QueueRequestBody=6
    }

    public enum ModuleApiLogPort
    {
        IncomingHttpRequestBody = 2,
        OutcomingHttpResponseBody=3,
        HttpRequestUrl = 4
    }
}
