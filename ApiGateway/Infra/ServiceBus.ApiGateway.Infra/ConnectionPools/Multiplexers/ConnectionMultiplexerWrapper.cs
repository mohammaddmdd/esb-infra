using System;
using StackExchange.Redis;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers
{
    public abstract class ConnectionMultiplexerWrapper : IDisposable
    {
        public IConnectionMultiplexer Multiplexer { get; set; }

        public void Dispose()
        {
            Multiplexer?.Dispose();
        }
    }
}