using ServiceBus.ApiGateway.Core.Infra.Configuration.Concretes;
using System.Collections.ObjectModel;

namespace ServiceBus.ApiGateway.Infra.Config
{
    public static class ApplicationConfig
    {
        public static ReadOnlyDictionary<string, string> Build()
        {
            return new ConfigurationBuilder()
                .AddAppSettings()
                .Build();
        }
    }
}