using System;

namespace ServiceBus.ApiGateway.Core.Infra.Log
{
    public interface ILogicalThreadDictionary
    {
        string Get(string item);

        IDisposable Set(string item, object value);
    }
}
