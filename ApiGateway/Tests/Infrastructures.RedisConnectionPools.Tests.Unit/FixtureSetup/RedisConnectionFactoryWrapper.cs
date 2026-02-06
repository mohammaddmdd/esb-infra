using FakeItEasy;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Factories;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using StackExchange.Redis;

namespace Infrastructures.RedisConnectionPools.Tests.Unit.FixtureSetup
{
    internal class RedisConnectionFactoryWrapper<T> : RedisConnectionFactory<T> where T : ConnectionMultiplexerWrapper, new()
    {
        public RedisConnectionFactoryWrapper()
            : base(new ConfigurationOptions(), A.Fake<ILogger<RedisConnectionFactory<T>>>()) { }

        protected override T CreateInstance()
        {
            var mockMultiplexer = new Mock<IConnectionMultiplexer>();
            mockMultiplexer.Setup(_ => _.GetCounters()).Returns(new MockServerCounters());
            mockMultiplexer.Setup(_ => _.IsConnected).Returns(true);

            var mockDatabase = new Mock<IDatabase>();

            mockMultiplexer
                .Setup(_ => _.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                .Returns(mockDatabase.Object);

            return new T() { Multiplexer = mockMultiplexer.Object };
        }

    }
}