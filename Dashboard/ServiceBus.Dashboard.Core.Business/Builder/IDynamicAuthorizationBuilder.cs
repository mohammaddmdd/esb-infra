using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Builder
{
    public interface IDynamicAuthorizationBuilder
    {
        IServiceCollection Services { get; }
    }
}
