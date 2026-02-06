using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.Cache;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using System;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool
{
    public abstract class LoadBalancedConnectionPool<T> : ConnectionPoolBase<T> where T : IDisposable
    {
        #region properties & constructors
        protected T[] Pool;
        private int _poolIndex = 0;
        protected bool IsResourceAvailable = true;
        private object _poolIndexLock = new object();
        protected object CreationLockObj = new object();
        private ICustomLoadBalancer<T> _customLoadBalancer;

        protected LoadBalancedConnectionPool(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory,
            ILogger logger, ICustomLoadBalancer<T> customLoadBalancer)
            : base(config, connectionFactory, logger)
        {
            _customLoadBalancer = customLoadBalancer;
        }
        #endregion

        public override T Get()
        {
            if (!IsResourceAvailable)
            {
                Logger.LogError($"Can not connect to the resource exception - resourceType :{TypeName} ");
                throw new CanNotConnectToTheResourceException();
            }

            var connection = _customLoadBalancer.Get(Pool, CreationLockObj, Config.PoolMaxSize) ?? GetFromManaualLoadBalancedPool();
            if (connection == null)
                throw new CanNotConnectToTheResourceException();

            return connection;
        }

        public override void Return(T conection)
        {
            Logger.LogInformation($"loadBalanced pool doesn't need to return connection to pool - type: { TypeName } ");
        }

        public override void Dispose()
        {
            Logger.LogInformation($"try to dispose loadBalanced connection pool- type: { TypeName }");
            try
            {
                Timer.Dispose();

                for (int i = 0; i < Pool?.Length; i++)
                {
                    Pool[i]?.Dispose();
                    Pool[i] = default;
                }

                Logger.LogInformation($"loadBalanced connection pool disposed successfully - type: { TypeName }");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"failed to dispose loadBalanced connection pool - type: { TypeName }- {ex.Message}");
            }
        }

        #region protected & private methods

        private T GetFromManaualLoadBalancedPool()
        {
            Logger.LogInformation($"try to get connection from pool- type: { TypeName } - poolIndex : { _poolIndex}");
            var index = 0;
            lock (_poolIndexLock)
            {
                index = _poolIndex++;

                if (_poolIndex > 1000000)
                {
                    _poolIndex = 0;
                    Logger.LogInformation($"poolIndex reset to 0 - type: { TypeName } ");
                }
            }

            index = index % Config.PoolMaxSize;
            if (Pool[index] != null)
            {
                Logger.LogInformation($"a connection with index : {_poolIndex} returned from pool- type: { TypeName }");
                return Pool[index];
            }

            lock (CreationLockObj)
            {
                if (Pool[index] != null)
                {
                    Logger.LogInformation($"a connection with index : {_poolIndex} returned from pool- type: { TypeName }");
                    return Pool[index];
                }

                Logger.LogInformation($"pool with index : {_poolIndex} is null- try to create new connecton - type: { TypeName }");
                Pool[index] = ConnectionFactory.Create();
                Logger.LogInformation($"a new connecton created - type: { TypeName }");

            }

            return Pool[index];
        }

        protected override void CreatePool()
        {
            Logger.LogInformation($"try to create loadBalanced connection pool. type: { TypeName }");
            Pool = new T[Config.PoolMaxSize];
            Logger.LogInformation($"queue based loadBalanced created successfully. type: { TypeName }");
        }

        protected override void ConnectionHealthCheck(object state)
        {

            CheckValidationState();

            CheckResourceConnectivity();

        }

        protected abstract void CheckValidationState();

        protected virtual void CheckResourceConnectivity()
        {

            if (Pool.Any(item => item != null))
            {
                IsResourceAvailable = true;
                return;
            }

            IsResourceAvailable = false;
            Logger.LogInformation($"All connections are null. Then connection resource is in trouble! type: { TypeName }");
        }
        #endregion
    }

}