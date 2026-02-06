using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum SystemHeaderType
    {
        ApiKey = 1,
        ClientIp = 2,
        RequestId = 3,
        Flag = 4,
    }
}