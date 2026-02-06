using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum HttpMethodType : byte
    {
        Get = 0,
        Post = 1,
        Delete = 2,
        Put = 3,
        Options = 4,
        Head = 5,
        Patch = 6,
        Trace = 7
    }
}
