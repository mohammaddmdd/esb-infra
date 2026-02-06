using System;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core
{
    public static class ServiceLocator
    {
        public static ICurrentServiceLocator Current { get; private set; }

        public static void SetServiceLocator(Func<ICurrentServiceLocator> create)
        {
            Current = create?.Invoke();
        }
    }
}