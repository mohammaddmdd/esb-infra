using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using StackExchange.Redis;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools
{
    public class RedisCustomLoadBalancer<T> : ICustomLoadBalancer<T> where T : ConnectionMultiplexerWrapper
    {
        #region properties & constructors
        private readonly IConnectionFactory<T> _connectionFactory;

        public RedisCustomLoadBalancer(IConnectionFactory<T> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        #endregion

        public T Get(T[] pool, object creationLockObj, int poolMaxSize)
        {
            var availableConnectionsInPool = pool.Where(connection => connection != null).Count();
            if (availableConnectionsInPool == poolMaxSize)
                return pool.OrderBy(connection => GetConnection(connection).GetCounters().TotalOutstanding).First();

            int firstEmptyPlaceInPool = 0;
            lock (creationLockObj)
            {
                var connectionNumbers = pool.Where(connection => connection != null).Count();
                if (connectionNumbers == poolMaxSize)
                    return pool.OrderBy(connection => GetConnection(connection).GetCounters().TotalOutstanding).First();

                firstEmptyPlaceInPool = pool.Select((connection, index) => new { Connection = connection, Index = index })
                    .Where(x => x.Connection == null)
                    .Select(x => x.Index)
                    .First();

                pool[firstEmptyPlaceInPool] = _connectionFactory.Create();
            }
            return pool[firstEmptyPlaceInPool];
        }

        private IConnectionMultiplexer GetConnection(T connection)
        {
            return connection.Multiplexer;
        }
    }
}