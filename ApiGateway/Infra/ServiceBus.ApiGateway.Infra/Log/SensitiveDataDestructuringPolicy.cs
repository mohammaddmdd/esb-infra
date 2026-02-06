using Serilog.Core;
using Serilog.Events;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Collections.Generic;
using System.Reflection;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class SensitiveDataDestructuringPolicy : IDestructuringPolicy
    {
        private readonly LogOptions _logOptions;
        public SensitiveDataDestructuringPolicy(LogOptions logOptions)
        {
            _logOptions = logOptions;
        }
        public bool TryDestructure(object value, ILogEventPropertyValueFactory propertyValueFactory, out LogEventPropertyValue result)
        {
            var request = value as EndPointModel;
            if (request == null)
            {
                result = null;
                return false;
            }
            else
            {
                var props = value.GetType().GetTypeInfo().DeclaredProperties;
                var logEventProperties = new List<LogEventProperty>();

                foreach (var propertyInfo in props)
                {
                    switch (propertyInfo.Name)
                    {
                        case nameof(request.MethodName):
                            logEventProperties.Add(
                                new LogEventProperty(propertyInfo.Name, propertyValueFactory.CreatePropertyValue(request.MethodName.RemoveQueryStringKeys(_logOptions.NoLogItems))));
                            break;
                        default:
                            logEventProperties.Add(new LogEventProperty(propertyInfo.Name, propertyValueFactory.CreatePropertyValue(propertyInfo.GetValue(value))));
                            break;
                    }
                }

                result = new StructureValue(logEventProperties);
                return true;
            }
        }
    }
}
