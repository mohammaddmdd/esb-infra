using ServiceBus.ApiGateway.Core.Infra.Configuration.Concretes;
using ServiceBus.ApiGateway.Core.Infra.Configuration.Core.Interfaces;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Enums;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Configuration.Configs
{
    public static class InjectorExtensions
    {
        public static IInjector RegisterFinxConfiguration(this IInjector injector)
        {
            injector.Register(typeof(IOptions<>), typeof(Options<>), InjectorLifestyle.Singleton);

            return injector;
        }
    }
}