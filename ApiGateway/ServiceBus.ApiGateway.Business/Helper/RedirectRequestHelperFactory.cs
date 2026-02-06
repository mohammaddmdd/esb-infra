using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Helper
{
    public class RedirectRequestHelperFactory : IRedirectRequestHelperFactory
    {
        public IRedirectRequestHelper GetHandler(ESBConnectionType esbConnectionType, ModuleType moduleType)
        {
            IRedirectRequestHelper redirectRequestHelper =
                esbConnectionType == ESBConnectionType.PassThrough
                ? (IRedirectRequestHelper)new PassThroughRequestHelper()
                : new RestApiRequestHelper();

            return redirectRequestHelper;
        }
    }
}
