using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Headers
{
    public interface ISystemHeaderResolverFactory
    {
        ISystemHeaderResolver GetResolver(SystemHeaderType systemHeaderType);
    }
}