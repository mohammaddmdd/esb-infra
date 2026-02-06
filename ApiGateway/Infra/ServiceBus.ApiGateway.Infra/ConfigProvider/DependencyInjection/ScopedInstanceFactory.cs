using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;

namespace infrastructures.configprovider
{
    public class ScopedInstanceFactory : IScopedInstanceFactory
    {
        private ILogger _logger;
        public IServiceProvider _serviceProvider { get; private set; }

        public ScopedInstanceFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public TScopedlifescycleInstance Create<TScopedlifescycleInstance>() where TScopedlifescycleInstance : class
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    return scope.ServiceProvider.GetRequiredService<TScopedlifescycleInstance>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                throw;
            }
        }
    }
}
