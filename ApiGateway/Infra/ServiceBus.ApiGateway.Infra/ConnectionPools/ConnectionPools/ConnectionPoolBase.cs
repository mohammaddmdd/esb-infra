using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.ConnectionPools;
using ServiceBus.ApiGateway.Infra.Cache;
using System;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools
{
    public abstract class ConnectionPoolBase<T> : IConnectionPool<T>, IDisposable where T : IDisposable
    {
        #region properties & constructors
        protected readonly ConnectionPoolConfig Config;
        protected IConnectionFactory<T> ConnectionFactory;
        protected System.Threading.Timer Timer;
        protected readonly ILogger Logger;
        protected readonly string TypeName;

        protected ConnectionPoolBase(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory, ILogger logger)
        {
            Logger = logger;
            TypeName = typeof(T).ToString();
            Config = config;
            ConnectionFactory = connectionFactory;

            Logger.LogInformation($"try to create connection pool- type: { TypeName }");
            CreatePool();
            Logger.LogInformation($"connection pool created successfully- type: { TypeName }");

            Task.Run(()=>
            {
                Logger.LogInformation($"try to init connection pool- type: { TypeName }");
                InitPool();
                Logger.LogInformation($"connection pool initialization ends successfully - type: { TypeName }");

                Timer = new System.Threading.Timer(
                   ConnectionHealthCheck,
                   null,
                   TimeSpan.FromSeconds(config.HealthCheckStartTimeInSeconds),
                   TimeSpan.FromSeconds(config.HealthCheckPeriodTimeInSeconds));
            });
            
        }
        #endregion

        public abstract T Get();

        public abstract void Return(T conection);

        public abstract void Dispose();

        #region private & protected methods
        protected abstract void InitPool();
        protected abstract void CreatePool();
        protected abstract void ConnectionHealthCheck(object state);
        #endregion

    }
}