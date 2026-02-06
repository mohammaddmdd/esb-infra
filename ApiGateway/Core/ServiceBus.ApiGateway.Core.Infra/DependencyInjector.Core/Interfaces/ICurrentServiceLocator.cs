using System;

namespace ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Interfaces
{
    public interface ICurrentServiceLocator
    {
        T GetInstance<T>() where T : class;

        object GetInstance(Type type);
    }
}