using ServiceBus.ApiGateway.Infra.ConnectionPools;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;

namespace Infrastructures.RedisConnectionPools.Tests.Unit.FixtureSetup
{
    internal class FakeInvalidRedisConnectionFactory<T> : IConnectionFactory<T> where T : ConnectionMultiplexerWrapper, new()
    {
        public T Create()
        {
            return default;

        }

        public T RenewIfNotInValidState(T polledConnection)
        {
            return default;
        }

    }
}