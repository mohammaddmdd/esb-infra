using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess
{
    public delegate Task EsbRequestDelegate(RequestContext context);

}
