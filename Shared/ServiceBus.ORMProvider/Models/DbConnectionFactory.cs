using System;
using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ORMProvider.Interfaces;

namespace ServiceBus.ORMProvider.Models
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly ILogger<DbConnectionFactory> _logger;
        private ConcurrentDictionary<string, Lazy<IDbConnection>> _connections;
        private DateTime _lastDisposeTime = DateTime.Now;
        private readonly object _lifecycleMonitor = new object();
        private readonly DbConnectionOptions _dbConnectionOptions;
        public DbConnectionFactory(ILogger<DbConnectionFactory> logger, DbConnectionOptions dbConnectionOptions)
        {
            _connections = new ConcurrentDictionary<string, Lazy<IDbConnection>>();
            _logger = logger;
            _dbConnectionOptions = dbConnectionOptions;
        }

        public ConcurrentDictionary<string, Lazy<IDbConnection>> Connections
        {
            get => _connections;
            set => _connections = value;
        }

        public IDbConnection GetSingletonConnection<TDbConnection>(string connectionKey, string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new()
        {
            try
            {
                var connection = _connections.GetOrAdd(connectionKey,
                    con => new Lazy<IDbConnection>(() => CreateConnection<TDbConnection>(dbKind, connectionName, connectionString),
                        LazyThreadSafetyMode.ExecutionAndPublication)
                ).Value;

                _logger.LogTrace($"Try to get singleton connection. State: {connection.State}");

                if (connection.State == ConnectionState.Closed || connection.State == ConnectionState.Broken)
                    throw new Exception("Connection state is not valid");

                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error SingletonCreateConnection:{connectionName} - dbKind:{dbKind} -- {ex.Message}");
                lock (_lifecycleMonitor)
                {
                    if (_lastDisposeTime.AddMinutes(_dbConnectionOptions.SleepRetryConnectionTime) < DateTime.Now)
                    {
                        try
                        {
                            _connections.TryRemove(connectionKey, out var remove);
                            remove.Value.Close();
                            remove.Value.Dispose();
                            _lastDisposeTime = DateTime.Now;
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(e, "cannot dispose sql connection");
                        }
                    }
                }
                throw new ExternalException("Can Not Create Db Connection");
            }
        }

        public IDbConnection GetConnection<TDbConnection>(string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new()
        {
            try
            {
                var connection = CreateConnection<TDbConnection>(dbKind, connectionName, connectionString);

                if (connection.State == ConnectionState.Closed)
                    connection.Open();

                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error CreateConnection:{connectionName} - dbKind:{dbKind} -- {ex.Message}");
                throw new ExternalException("Can Not Create Db Connection");
            }
        }

        private IDbConnection CreateConnection<TDbConnection>(string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new()
        {
            try
            {
                _logger.LogDebug($"Try to create connection. dbKind: {dbKind}, connectionName: {connectionName}.");
                string connString;
                switch (dbKind)
                {
                    case "sql":
                        connString = _dbConnectionOptions.SqlConnections.Values
                            .FirstOrDefault(f => f.Name.Equals(connectionName, StringComparison.OrdinalIgnoreCase))
                            ?.ConnectionString;
                        break;
                    case "mysql":
                        connString = _dbConnectionOptions.MySqlConnections.Values
                            .FirstOrDefault(f => f.Name.Equals(connectionName, StringComparison.OrdinalIgnoreCase))
                            ?.ConnectionString;
                        break;
                    case "oracle":
                        connString = _dbConnectionOptions.OracleConnections.Values
                            .FirstOrDefault(f => f.Name.Equals(connectionName, StringComparison.OrdinalIgnoreCase))
                            ?.ConnectionString;
                        break;
                    default:
                        connString = connectionString;
                        break;
                }

                if (string.IsNullOrWhiteSpace(connString))
                    throw new NullReferenceException($@"appSetting DbConnection null");

                var connection = new TDbConnection { ConnectionString = connString };
                connection.Open();

                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error CreateConnection:{connectionName} - dbKind:{dbKind} -- {ex.Message}");
                throw;
            }
        }
    }
}
