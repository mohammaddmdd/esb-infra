using Microsoft.Extensions.DependencyInjection;
using System;

namespace ServiceBus.ApiGateway.Infra.DI
{
    public class ScopeAccessor
    {
        public ScopeAccessor(IServiceProvider serviceProvider)
        {
            IServiceScopeFactory serviceScopeFactory = serviceProvider.GetService<IServiceScopeFactory>();
            ServiceScope = serviceScopeFactory.CreateScope();
        }

        public IServiceScope ServiceScope { get; }
    }
}
