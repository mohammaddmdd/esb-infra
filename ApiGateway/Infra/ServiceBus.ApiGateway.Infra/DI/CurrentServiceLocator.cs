using System;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Interfaces;

namespace ServiceBus.ApiGateway.Infra.DI
{
    public class CurrentServiceLocator : ICurrentServiceLocator
    {
        private readonly IInjector _injector;

        public CurrentServiceLocator(IInjector injector)
        {
            this._injector = injector;
        }

        public T GetInstance<T>() where T : class => _injector.GetInstance<T>();

        public object GetInstance(Type type) => _injector.GetInstance(type);
    }
}
