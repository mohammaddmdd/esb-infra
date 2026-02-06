using Infrastructures.CircuitBreaker.CacheProvider;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;
using ServiceBus.ApiGateway.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Log;

namespace ServiceBus.ApiGateway.NewWebApi.WireUps
{
    public class CircuitBreakerBootstrapper
    {
        public static void WireUp(IServiceCollection services)
        {
            services.AddSingleton<ICircuitBreakerContainer, CircuitBreakerContainer>();
            services.AddSingleton<ICircuitBreakerFactory, CircuitBreakerFactory>();
            services.AddSingleton<ICircuitBreakerRepository, CircuitBreakerRepository>();
            services.AddSingleton<ICircuitBreakerCacheProvider, CircuitBreakerRedisCacheProvider>();
            //services.AddScoped<IBrokenApiFinder, BrokenApiFinder>();
            //services.AddSingleton<ICircuitStateMonitor, CircuitStateMonitor>();
            services.AddSingleton<IApiCircuitBreakerProtectorFactory, CircuitBreakerProtectionFactory>();
            services.AddSingleton<ICircuitBreakerProtectionSterateyFactory, CircuitBreakerProtectionFactory>();
            services.AddScoped(typeof(ICircuitBreakerConfigableLogger<>), typeof(CircuitBreakerConfigableLogger<>));
            services.AddSingleton<ICircuitBreakerConfigableLoggerFactory>(sp => {
                var instanceFacory = sp.GetService<IScopedInstanceFactory>();
                return new CircuitBreakerConfigableLoggerFactory(instanceFacory, ConfigableLoggerType.Esb);
            });
        }
    }
}