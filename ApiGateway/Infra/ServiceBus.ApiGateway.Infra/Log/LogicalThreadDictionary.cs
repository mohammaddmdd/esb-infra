using Serilog.Context;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class LogicalThreadDictionary: ILogicalThreadDictionary
    {
        public string Get(string item)
        {
            throw new NotImplementedException();
        }

        public IDisposable Set(string item, object value)
        {
            return LogContext.PushProperty(item, value);
        }
    }
}
