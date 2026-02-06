using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ModuleType : byte
    {
        Restful = 0,
        Soap = 1,
        OwinQueue = 2,
    }
}