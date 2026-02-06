using System;
using System.Collections.Generic;
using System.Reflection;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Enums;

namespace ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Interfaces
{
    public interface IInjector
    {
        void Register<TService, TImplementation>(InjectorLifestyle lifestyle = InjectorLifestyle.Transient)
            where TService : class
            where TImplementation : class, TService;

        void Register(Type service, Type implementation, InjectorLifestyle lifestyle = InjectorLifestyle.Transient);

        void RegisterCollection(Type serviceType, params Assembly[] assemblies);

        IEnumerable<object> GetAllInstances(Type serviceType);

        object GetInstance(Type serviceType);

        TService GetInstance<TService>() where TService : class;

        void Register<TService>(Func<TService> instanceCreator, InjectorLifestyle lifestyle = InjectorLifestyle.Transient)
            where TService : class;
        void Register<TService>() where TService : class;
    }
}