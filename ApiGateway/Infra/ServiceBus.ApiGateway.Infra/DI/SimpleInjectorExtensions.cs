using Microsoft.Extensions.DependencyInjection;
using SimpleInjector;
using SimpleInjector.Diagnostics;
using SimpleInjector.Lifestyles;
using System;
using System.Linq;
using System.Reflection;

namespace ServiceBus.ApiGateway.Infra.DI
{
    public static class SimpleInjectorExtensions
    {
        //private static readonly object ServiceScopeKey = new object();

        public static void EnableSimpleInjectorAutoCrossWiring(this IServiceCollection services, Container container)
        {
            if (container == null)
            {
                throw new ArgumentNullException(nameof(container));
            }

            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            IServiceProvider serviceProvider = services.BuildServiceProvider();
            container.Register<ScopeAccessor>(Lifestyle.Scoped);
            container.RegisterSingleton(serviceProvider);

            AutoCrossWireAspNetComponents(container, serviceProvider, services);
        }

        private static void AutoCrossWireAspNetComponents(Container container, IServiceProvider serviceProvider, IServiceCollection services)
        {
            if (container.Options.DefaultScopedLifestyle == null)
            {
                throw new InvalidOperationException(
                    "To be able to allow auto cross-wiring, please ensure that the container is configured with a " +
                    "default scoped lifestyle by setting the Container.Options.DefaultScopedLifestyle property " +
                    "with the required scoped lifestyle for your type of application. In ASP.NET Core, the typical " +
                    $"lifestyle to use is the {nameof(AsyncScopedLifestyle)}. " +
                    "See: https://simpleinjector.org/lifestyles#scoped");
            }

            //CrossWireServiceScope(container, serviceProvider);

            container.ResolveUnregisteredType += (sender, e) =>
            {
                if (e.Handled)
                {
                    return;
                }

                Type serviceType = e.UnregisteredServiceType;

                ServiceDescriptor descriptor = FindServiceDescriptor(services, serviceType);

                if (descriptor != null)
                {
                    Lifestyle lifestyle = ToLifestyle(descriptor.Lifetime);

                    Registration registration;

                    // Create a cross-wire registration that calls back into the .NET Core container.
                    if (lifestyle == Lifestyle.Singleton || lifestyle == Lifestyle.Transient)
                    {
                        registration = lifestyle.CreateRegistration(
                            serviceType,
                            () => serviceProvider.GetRequiredService(serviceType),
                            container);
                    }
                    else
                    {
                        registration = lifestyle.CreateRegistration(
                            serviceType,
                            () => container.GetInstance<ScopeAccessor>().ServiceScope.ServiceProvider.GetRequiredService(serviceType),
                            container);
                    }

                    // Apply the required suppressions.
                    if (lifestyle == Lifestyle.Transient && typeof(IDisposable).IsAssignableFrom(serviceType))
                    {
                        registration.SuppressDiagnosticWarning(
                            DiagnosticType.DisposableTransientComponent,
                            justification: "This is a cross-wired service. ASP.NET will ensure it gets disposed.");
                    }

                    e.Register(registration);
                }
            };
        }

        private static ServiceDescriptor FindServiceDescriptor(IServiceCollection services, Type serviceType)
        {
            // In case there are multiple descriptors for a given type, .NET Core will use the last descriptor
            // when one instance is resolved. We will have to get this last one as well.
            ServiceDescriptor descriptor = services.LastOrDefault(d => d.ServiceType == serviceType);

            if (descriptor == null && serviceType.GetTypeInfo().IsGenericType)
            {
                // In case the registration is made as open-generic type, the previous query will return null,
                // and we need to go find the last open generic registration for the service type.
                var serviceTypeDefinition = serviceType.GetTypeInfo().GetGenericTypeDefinition();
                descriptor = services.LastOrDefault(d => d.ServiceType == serviceTypeDefinition);
            }

            return descriptor;
        }

        private static Lifestyle ToLifestyle(ServiceLifetime lifetime)
        {
            switch (lifetime)
            {
                case ServiceLifetime.Singleton: return Lifestyle.Singleton;
                case ServiceLifetime.Scoped: return Lifestyle.Scoped;
                default: return Lifestyle.Transient;
            }
        }

    }
}
