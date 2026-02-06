using Microsoft.AspNetCore.Http.Features;
using Simulator.Shared.Delegates;
using Simulator.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Models.ContextModels
{
    public class AppBuilder : IAppBuilder
    {
        private const string ServerFeaturesKey = "server.Features";
        private const string ApplicationServicesKey = "application.Services";

        private readonly IList<Func<SimulatorRequestDelegate, SimulatorRequestDelegate>> _components = new List<Func<SimulatorRequestDelegate, SimulatorRequestDelegate>>();
        private SimulatorRequestDelegate _requestDelegate;

        public SimulatorRequestDelegate RequestDelegate
        {
            get
            {
                if (_requestDelegate == null)
                {
                    try
                    {
                        if (_requestDelegate == null)
                            _requestDelegate = Build();
                    }
                    catch (Exception ex)
                    {

                        throw;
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

        public IAppBuilder Use(Func<SimulatorRequestDelegate, SimulatorRequestDelegate> middleware)
        {
            _components.Add(middleware);
            return this;
        }      

        public SimulatorRequestDelegate Build()
        {
            SimulatorRequestDelegate app = context =>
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
