using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra
{
    public interface IAppOptions<TOptions> where TOptions : class, new()
    {
        TOptions Value { get; }
    }
}
