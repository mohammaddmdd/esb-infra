using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation
{
    public class AppBuilder : IAppBuilder
    {
        private const string ServerFeaturesKey = "server.Features";
        private const string ApplicationServicesKey = "application.Services";

        private readonly IList<Func<EsbRequestDelegate, EsbRequestDelegate>> _components = new List<Func<EsbRequestDelegate, EsbRequestDelegate>>();
        private EsbRequestDelegate _requestDelegate;
        private static Mutex mutex = new Mutex();

        public EsbRequestDelegate RequestDelegate
        {
            get
            {
                if (_requestDelegate == null)
                {
                    try
                    {
                        mutex.WaitOne();
                        if (_requestDelegate == null)
                            _requestDelegate = Build();
                    }
                    catch (System.Exception ex)
                    {

                        throw;
                    }
                    finally
                    {
                        mutex.ReleaseMutex();
                    }
                }
                return _requestDelegate;
            }
        }

        public AppBuilder(IServiceProvider serviceProvider)
        {
            Properties = new Dictionary<string, object>(StringComparer.Ordinal);
            ApplicationServices = serviceProvider;
        }

        public AppBuilder(IServiceProvider serviceProvider, object server)
            : this(serviceProvider)
        {
            SetProperty(ServerFeaturesKey, server);
        }

        private AppBuilder(AppBuilder builder)
        {
            Properties = new CopyOnWriteDictionary<string, object>(builder.Properties, StringComparer.Ordinal);
        }

        public IServiceProvider ApplicationServices
        {
            get
            {
                return GetProperty<IServiceProvider>(ApplicationServicesKey);
            }
            set
            {
                SetProperty<IServiceProvider>(ApplicationServicesKey, value);
            }
        }

        public IFeatureCollection ServerFeatures
        {
            get
            {
                return GetProperty<IFeatureCollection>(ServerFeaturesKey);
            }
        }

        public IDictionary<string, object> Properties { get; }

        private T GetProperty<T>(string key)
        {
            object value;
            return Properties.TryGetValue(key, out value) ? (T)value : default(T);
        }

        private void SetProperty<T>(string key, T value)
        {
            Properties[key] = value;
        }

        public IAppBuilder Use(Func<EsbRequestDelegate, EsbRequestDelegate> middleware)
        {
            _components.Add(middleware);
            return this;
        }

        public IAppBuilder New()
        {
            return new AppBuilder(this);
        }

        public EsbRequestDelegate Build()
        {
            EsbRequestDelegate app = context =>
            {
                var endpoint = context.GetEndpoint();
                var endpointRequestDelegate = endpoint?.MyRequestDelegate;
                if (endpointRequestDelegate != null)
                {
                    var message =
                        $"The request reached the end of the pipeline without executing the endpoint: '{endpoint.DisplayName}'. " +
                        $"Please register the EndpointMiddleware using '{nameof(IAppBuilder)}.UseEndpoints(...)' if using " +
                        $"routing.";
                    throw new InvalidOperationException(message);
                }

                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                return Task.CompletedTask;
            };

            foreach (var component in _components.Reverse())
            {
                app = component(app);
            }

            return app;
        }

    }

}
