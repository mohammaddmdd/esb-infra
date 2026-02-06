using FakeItEasy;
using FluentAssertions;
using Infrastructures.RedisConnectionPools.Tests.Unit.FixtureSetup;
using Infrastructures.RedisConnectionPools.Tests.Unit.Redis_LoadBalanced_ConnectionPool_WithInitWhenNeed;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Infra.Cache;
using ServiceBus.ApiGateway.Infra.ConnectionPools;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using System;
using Xunit;

namespace Infrastructures.RedisConnectionPools.Tests.Unit.CustomLoadBalanceWithTotalOutstanding
{
    public class Redis_CustomLoadBalanced_ConnectionPool_WithInit_WhenNeed_Tests
    {
        #region properties & constructors
        private int _poolMaxSize = 10;
        private ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<InfraConnectionMultiPlexer>> _logger = A.Fake<ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<InfraConnectionMultiPlexer>>>();
        IConnectionFactory<InfraConnectionMultiPlexer> _connectionFactory;
        ConnectionPoolConfig _poolConfig;
        ICustomLoadBalancer<InfraConnectionMultiPlexer> _customLoadBalancer = new NullObjectCustomLoadBalancer<InfraConnectionMultiPlexer>();
        Redis_LoadBalanced_ConnectionPool_WithInitWhenNeed_Wrapper<InfraConnectionMultiPlexer> _sut;

        public Redis_CustomLoadBalanced_ConnectionPool_WithInit_WhenNeed_Tests()
        {
            _connectionFactory = new RedisConnectionFactoryWrapper<InfraConnectionMultiPlexer>();
            _customLoadBalancer = new RedisCustomLoadBalancer<InfraConnectionMultiPlexer>(_connectionFactory);
            _poolConfig = new ConnectionPoolConfig() { PoolMaxSize = _poolMaxSize, HealthCheckStartTimeInSeconds = 60, HealthCheckPeriodTimeInSeconds = 120 };
        }
        #endregion

        [Fact]
        public void On_construction_it_should_create_only_one_connections()
        {
            _sut = BuildSut();
            _sut.GetAvailableConnectionNumbers().Should().Be(1);
        }

        [Fact]
        public void Upon_number_of_get_calls_it_should_create_needed_connections()
        {
            _sut = BuildSut();
            var randomAccessNumber = new Random().Next(1, _poolMaxSize);
            for (int i = 0; i < randomAccessNumber; i++)
                _sut.Get();

            _sut.GetAvailableConnectionNumbers().Should().Be(randomAccessNumber + 1);
        }

        [Fact]
        public void On_dispose_it_should_dispose_all_pool_connections()
        {
            _sut = BuildSut();
            _sut.Get();
            _sut.Dispose();
            _sut.GetAvailableConnectionNumbers().Should().Be(0);
        }

        [Fact]
        public void On_a_specified_period_time_it_should_check_connection_Healthiness()
        {
            BuildSutAndCreateSomeConnections();
            _sut.BreakeSomeConnection();
            _sut.CheckConnectionsHealthiness();
            _sut.GetValidConnectionNumbers().Should().Be(_sut.GetAvailableConnectionNumbers());
        }

        [Fact]
        public void After_connection_Healthiness_check_if_Pool_Not_containt_any_connection_then_on_calling_get_it_should_throws_exceptionAsync()
        {
            _connectionFactory = new FakeInvalidRedisConnectionFactory<InfraConnectionMultiPlexer>();
            _sut = BuildSut();
            _sut.CheckConnectionsHealthiness();

            Func<InfraConnectionMultiPlexer> act = () => _sut.Get();

            act.Should().Throw<CanNotConnectToTheResourceException>();
        }

        [Fact]
        public void If_resource_is_unavailable_then_connection_goes_in_available_state_after_healthcheck_it_should_get_connection_again()
        {
            _sut = BuildSut();

            var fakeInvalidFactory = new FakeInvalidRedisConnectionFactory<InfraConnectionMultiPlexer>();
            _sut.SetFactory(fakeInvalidFactory);
            _sut.CheckConnectionsHealthiness();

            _sut.SetFactory(_connectionFactory);
            _sut.CheckConnectionsHealthiness();

            var connection = _sut.Get();
            connection.Should().NotBeNull();
        }

        #region private methods
        private Redis_LoadBalanced_ConnectionPool_WithInitWhenNeed_Wrapper<InfraConnectionMultiPlexer> BuildSut()
        {
            return new Redis_LoadBalanced_ConnectionPool_WithInitWhenNeed_Wrapper<InfraConnectionMultiPlexer>(
                _poolConfig, _connectionFactory, _logger, _customLoadBalancer);
        }

        private void BuildSutAndCreateSomeConnections()
        {
            _sut = BuildSut();
            var randomAccessNumber = new Random().Next(1, _poolMaxSize);
            for (int i = 0; i < randomAccessNumber; i++)
                _sut.Get();
        }

        #endregion
    }
}