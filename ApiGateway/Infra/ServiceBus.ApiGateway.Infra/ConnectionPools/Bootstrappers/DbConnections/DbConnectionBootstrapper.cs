using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using Oracle.ManagedDataAccess.Client;
using Quartz.Util;
using ServiceBus.ApiGateway.Business.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Cache;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using Microsoft.Data.SqlClient;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.DbConnections
{
    public class DbConnectionBootstrapper
    {
        public static void Wireup_Sql_LoadBalancedPools(DbConnectionOptions dbConnectionOptions, IServiceCollection services)
        {
            services.AddSingleton<ICustomLoadBalancer<SqlConnection>, NullObjectCustomLoadBalancer<SqlConnection>>();
            var serviceProvider = services.BuildServiceProvider();
            var factoryLogger = serviceProvider.GetService<ILogger<DbConnectionFactory<SqlConnection>>>();
            var customLoadBalancer = serviceProvider.GetService<ICustomLoadBalancer<SqlConnection>>();

            if (dbConnectionOptions.SqlConnections != null && dbConnectionOptions.SqlConnections.Any())
                foreach (var item in dbConnectionOptions.SqlConnections?.Values)
                    ReqisterSqlConnectionPool(item, serviceProvider, factoryLogger, customLoadBalancer);

            //dbConnectionOptions.SqlConnections?.ForEach(connectionModel =>
            //{
            //    ReqisterSqlConnectionPool(connectionModel, serviceProvider, factoryLogger, customLoadBalancer);
            //});
        }
        public static void Wireup_MySql_LoadBalancedPools(DbConnectionOptions dbConnectionOptions, IServiceCollection services)
        {
            services.AddSingleton<ICustomLoadBalancer<MySqlConnection>, NullObjectCustomLoadBalancer<MySqlConnection>>();
            var serviceProvider = services.BuildServiceProvider();
            var factoryLogger = serviceProvider.GetService<ILogger<DbConnectionFactory<MySqlConnection>>>();
            var customLoadBalancer = serviceProvider.GetService<ICustomLoadBalancer<MySqlConnection>>();

            if (dbConnectionOptions.MySqlConnections != null && dbConnectionOptions.MySqlConnections.Any())
                foreach (var item in dbConnectionOptions.MySqlConnections?.Values)
                    RegisterMySqlConnectionPool(item, serviceProvider, factoryLogger, customLoadBalancer);

            //dbConnectionOptions.MySqlConnections?.ForEach(connectionModel =>
            //{
            //    RegisterMySqlConnectionPool(connectionModel, serviceProvider, factoryLogger, customLoadBalancer);
            //});
        }

        public static void Wireup_Oracle_LoadBalancedPools(DbConnectionOptions dbConnectionOptions, IServiceCollection services)
        {
            services.AddSingleton<ICustomLoadBalancer<OracleConnection>, NullObjectCustomLoadBalancer<OracleConnection>>();
            var serviceProvider = services.BuildServiceProvider();
            var factoryLogger = serviceProvider.GetService<ILogger<DbConnectionFactory<OracleConnection>>>();
            var customLoadBalancer = serviceProvider.GetService<ICustomLoadBalancer<OracleConnection>>();

            if (dbConnectionOptions.OracleConnections != null && dbConnectionOptions.OracleConnections.Any())
                foreach (var item in dbConnectionOptions.OracleConnections?.Values)
                    ReqisterOracleConnectionPool(item, serviceProvider, factoryLogger, customLoadBalancer);

            //dbConnectionOptions.OracleConnections?.ForEach(connectionModel =>
            //{
            //    ReqisterOracleConnectionPool(connectionModel, serviceProvider, factoryLogger, customLoadBalancer);
            //});
        }

        private static void ReqisterSqlConnectionPool(ConnectionModel<SqlConnection> connectionModel, ServiceProvider serviceProvider, ILogger<DbConnectionFactory<SqlConnection>> factoryLogger, ICustomLoadBalancer<SqlConnection> customLoadBalancer)
        {
            if (string.IsNullOrWhiteSpace(connectionModel.ConnectionString))
                return;

            var connectionFactory = new DbConnectionFactory<SqlConnection>(connectionModel.ConnectionString, factoryLogger);
            var config = new ConnectionPoolConfig
            {
                PoolMaxSize = connectionModel.ConnectionPoolMaxSize,
                HealthCheckStartTimeInSeconds = connectionModel.HealthCheckStartTimeInSeconds,
                HealthCheckPeriodTimeInSeconds = connectionModel.HealthCheckPeriodTimeInSeconds
            };
            if (connectionModel.InitPoolAtStartup)
            {
                var logger = serviceProvider.GetService<ILogger<LoadBalancedConnectionPoolWithInitAtStartup<SqlConnection>>>();
                connectionModel.ConnectionPool = new LoadBalancedConnectionPoolWithInitAtStartup<SqlConnection>
                    (config, connectionFactory, logger, customLoadBalancer);
            }
            else
            {
                var logger = serviceProvider.GetService<ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<SqlConnection>>>();
                connectionModel.ConnectionPool = new LoadBalancedConnectionPoolWithInitWhenNeed<SqlConnection>
                    (config, connectionFactory, logger, customLoadBalancer);
            }
        }
        private static void RegisterMySqlConnectionPool(ConnectionModel<MySqlConnection> connectionModel, ServiceProvider serviceProvider, ILogger<DbConnectionFactory<MySqlConnection>> factoryLogger, ICustomLoadBalancer<MySqlConnection> customLoadBalancer)
        {
            if (string.IsNullOrWhiteSpace(connectionModel.ConnectionString))
                return;

            var connectionFactory = new DbConnectionFactory<MySqlConnection>(connectionModel.ConnectionString, factoryLogger);
            var config = new ConnectionPoolConfig
            {
                PoolMaxSize = connectionModel.ConnectionPoolMaxSize,
                HealthCheckStartTimeInSeconds = connectionModel.HealthCheckStartTimeInSeconds,
                HealthCheckPeriodTimeInSeconds = connectionModel.HealthCheckPeriodTimeInSeconds
            };

            if (connectionModel.InitPoolAtStartup)
            {
                var logger = serviceProvider.GetService<ILogger<LoadBalancedConnectionPoolWithInitAtStartup<MySqlConnection>>>();
                connectionModel.ConnectionPool = new LoadBalancedConnectionPoolWithInitAtStartup<MySqlConnection>
                    (config, connectionFactory, logger, customLoadBalancer);
            }
            else
            {
                var logger = serviceProvider.GetService<ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<MySqlConnection>>>();
                connectionModel.ConnectionPool = new LoadBalancedConnectionPoolWithInitWhenNeed<MySqlConnection>
                    (config, connectionFactory, logger, customLoadBalancer);
            }
        }

        private static void ReqisterOracleConnectionPool(ConnectionModel<OracleConnection> connectionModel, ServiceProvider serviceProvider, ILogger<DbConnectionFactory<OracleConnection>> factoryLogger, ICustomLoadBalancer<OracleConnection> customLoadBalancer)
        {
            if (string.IsNullOrWhiteSpace(connectionModel.ConnectionString))
                return;

            var connectionFactory = new DbConnectionFactory<OracleConnection>(connectionModel.ConnectionString, factoryLogger);
            var config = new ConnectionPoolConfig
            {
                PoolMaxSize = connectionModel.ConnectionPoolMaxSize,
                HealthCheckStartTimeInSeconds = connectionModel.HealthCheckStartTimeInSeconds,
                HealthCheckPeriodTimeInSeconds = connectionModel.HealthCheckPeriodTimeInSeconds
            };
            if (connectionModel.InitPoolAtStartup)
            {
                var logger = serviceProvider.GetService<ILogger<LoadBalancedConnectionPoolWithInitAtStartup<OracleConnection>>>();
                connectionModel.ConnectionPool = new LoadBalancedConnectionPoolWithInitAtStartup<OracleConnection>
                    (config, connectionFactory, logger, customLoadBalancer);
            }
            else
            {
                var logger = serviceProvider.GetService<ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<OracleConnection>>>();
                connectionModel.ConnectionPool = new LoadBalancedConnectionPoolWithInitWhenNeed<OracleConnection>
                    (config, connectionFactory, logger, customLoadBalancer);
            }
        }
    }
}