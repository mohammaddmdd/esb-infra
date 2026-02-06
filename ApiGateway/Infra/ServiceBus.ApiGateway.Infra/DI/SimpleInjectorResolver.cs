using SimpleInjector;
using System;
using System.Collections.Generic;
using System.Reflection;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Enums;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core.Interfaces;

namespace ServiceBus.ApiGateway.Infra.DI
{
    public class SimpleInjectorResolver :IInjector
    {
        private readonly Container _container;

        public SimpleInjectorResolver(Container container)
        {
            _container = container;
        }

        public void Register<TService, TImplementation>(InjectorLifestyle lifestyle = InjectorLifestyle.Transient)
            where TService : class
            where TImplementation : class, TService
        {

            Lifestyle injectorLifeStyle = Lifestyle.Transient;
            if (lifestyle == InjectorLifestyle.Scoped)
            {
                injectorLifeStyle = Lifestyle.Scoped;
            }
            else if (lifestyle == InjectorLifestyle.Singleton)
            {
                injectorLifeStyle = Lifestyle.Singleton;
            }
            _container.Register<TService, TImplementation>(injectorLifeStyle);

        }

        public void RegisterCollection(Type serviceType, params Assembly[] assemblies)
        {
            _container.RegisterCollection(serviceType, assemblies);
        }


        public IEnumerable<object> GetAllInstances(Type serviceType)
        {
            return _container.GetAllInstances(serviceType);
        }

        public object GetInstance(Type serviceType)
        {
            return _container.GetInstance(serviceType);
        }

        public T GetInstance<T>() where T : class
        {
            return _container.GetInstance<T>();
        }

        public void Register<TService>() where TService : class
        {
            _container.Register<TService>();
        }

        public void Register<TService>(Func<TService> instanceCreator, InjectorLifestyle lifestyle = InjectorLifestyle.Transient) where TService : class
        {

            Lifestyle injectorLifeStyle = Lifestyle.Transient;
            if (lifestyle == InjectorLifestyle.Scoped)
            {
                injectorLifeStyle = Lifestyle.Scoped;
            }
            else if (lifestyle == InjectorLifestyle.Singleton)
            {
                injectorLifeStyle = Lifestyle.Singleton;
            }
            _container.Register(instanceCreator, injectorLifeStyle);

        }

        public void Register(Type service, Type implementation, InjectorLifestyle lifestyle = InjectorLifestyle.Transient)
        {

            Lifestyle injectorLifeStyle = Lifestyle.Transient;
            if (lifestyle == InjectorLifestyle.Scoped)
            {
                injectorLifeStyle = Lifestyle.Scoped;
            }
            else if (lifestyle == InjectorLifestyle.Singleton)
            {
                injectorLifeStyle = Lifestyle.Singleton;
            }
            _container.Register(service, implementation, injectorLifeStyle);

        }
    }
}
