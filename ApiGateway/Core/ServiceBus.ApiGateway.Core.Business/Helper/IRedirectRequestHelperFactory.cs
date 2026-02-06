using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public interface IRedirectRequestHelperFactory
    {
        IRedirectRequestHelper GetHandler(ESBConnectionType esbConnectionType, ModuleType moduleType);
    }
}
