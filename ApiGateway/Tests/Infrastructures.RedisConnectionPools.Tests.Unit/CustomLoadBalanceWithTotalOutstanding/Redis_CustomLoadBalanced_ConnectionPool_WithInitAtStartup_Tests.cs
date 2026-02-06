using FakeItEasy;
using FluentAssertions;
using Infrastructures.RedisConnectionPools.Tests.Unit.FixtureSetup;
using Infrastructures.RedisConnectionPools.Tests.Unit.Redis_LoadBalanced_ConnectionPool_WithInitAtStartup;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.Cache;
using ServiceBus.ApiGateway.Infra.ConnectionPools;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using System;
using Xunit;

namespace Infrastructures.RedisConnectionPools.Tests.Unit.CustomLoadBalanceWithTotalOutstanding.Redis_CustomLoadBalanced_ConnectionPool_WithInitAtStartup
{

    public class Redis_CustomLoadBalanced_ConnectionPool_WithInitAtStartup_Tests
    {
        #region properties & constructors
        ICustomLoadBalancer<InfraConnectionMultiPlexer> _customLoadBalancer;

        private int _poolMaxSize = 10;
        private ILogger<LoadBalancedConnectionPoolWithInitAtStartup<InfraConnectionMultiPlexer>> _logger = A.Fake<ILogger<LoadBalancedConnectionPoolWithInitAtStartup<InfraConnectionMultiPlexer>>>();
        IConnectionFactory<InfraConnectionMultiPlexer> _connectionFactory;
        ConnectionPoolConfig _poolConfig;
        Redis_LoadBalanced_ConnectionPool_WithInitAtStartup_Wrapper<InfraConnectionMultiPlexer> _sut;

        public Redis_CustomLoadBalanced_ConnectionPool_WithInitAtStartup_Tests()
        {
            _connectionFactory = new RedisConnectionFactoryWrapper<InfraConnectionMultiPlexer>();
            _customLoadBalancer = new RedisCustomLoadBalancer<InfraConnectionMultiPlexer>(_connectionFactory);
            _poolConfig = new ConnectionPoolConfig() { PoolMaxSize = _poolMaxSize, HealthCheckStartTimeInSeconds = 60, HealthCheckPeriodTimeInSeconds = 120 };
        }
        #endregion

        [Fact]
        public void On_construction_it_should_create_ad_fill_pool_of_connections_upon_pool_size()
        {
            _sut = BuildSut();
            _sut.GetAvailableConnectionNumbers().Should().Be(_poolMaxSize);
        }

        [Fact]
        public void On_dispose_it_should_dispose_all_pool_connections()
        {
            _sut = BuildSut();
            _sut.Dispose();
            _sut.GetAvailableConnectionNumbers().Should().Be(0);
        }

        [Fact]
        public void On_a_specified_period_time_it_should_check_connection_Healthiness()
        {
            _sut = BuildSut();
            _sut.CloseSomeConnection();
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
        private Redis_LoadBalanced_ConnectionPool_WithInitAtStartup_Wrapper<InfraConnectionMultiPlexer> BuildSut()
        {
            return new Redis_LoadBalanced_ConnectionPool_WithInitAtStartup_Wrapper<InfraConnectionMultiPlexer>(
               _poolConfig, _connectionFactory, _logger, _customLoadBalancer);
        }

        //private void BuildSutWithRealConnectionFactory()
        //{
        //    var connectionFactory = new DbConnectionFactory<InfraConnectionMultiPlexer>
        //        (ValidValues.ConnectionString, A.Fake<ILogger<DbConnectionFactory<InfraConnectionMultiPlexer>>>());

        //    _sut = new LoadBalancedConnectionPoolWithInitAtStartupWrapper<InfraConnectionMultiPlexer>(
        //        _poolConfig, connectionFactory, _logger, _customLoadBalancer);
        //}
        #endregion
    }
}
