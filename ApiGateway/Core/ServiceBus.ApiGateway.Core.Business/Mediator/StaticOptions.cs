using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace ServiceBus.ApiGateway.Core.Business.Mediator
{
    public class StaticOptions
    {
        public static RequestManagerOptions Options { get; set; }
    }
}
