using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.Common;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.DbConnections
{
    public class DbConnectionFactory<TDbConnection> : IConnectionFactory<TDbConnection> where TDbConnection : DbConnection, IDbConnection, new()
    {
        #region properties & constructors
        private string _connectionString;
        private readonly string _typeName;
        private readonly ILogger<DbConnectionFactory<TDbConnection>> _logger;

        public DbConnectionFactory(string connectionString, ILogger<DbConnectionFactory<TDbConnection>> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
            _typeName = typeof(TDbConnection).ToString();
        }
        #endregion

        public TDbConnection Create()
        {
            try
            {
                _logger.LogDebug($"try to create new connection of type: { _typeName }");
                var connection = new TDbConnection() { ConnectionString = _connectionString };
                connection.Open();

                _logger.LogDebug($"new connection of type: { _typeName } created");
                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error CreateConnection - typeName:{_typeName} -- {ex.Message}");
                return default;
            }
        }

        public TDbConnection RenewIfNotInValidState(TDbConnection pooledConnection)
        {
            //_logger.LogInformation($"connection state : {pooledConnection?.State} - type: { _typeName }");

            if (pooledConnection == null)
                return Create();

            if (pooledConnection.State == ConnectionState.Closed)
            {
                try
                {
                    pooledConnection.Open();
                    return pooledConnection;
                }
                catch (Exception ex) //InvalidOperationException
                {
                    _logger.LogWarning(ex, $"can not open connection ex: {ex.Message}");
                    return DisposeBrokenConnectionAndCreateNewOne(pooledConnection);
                }
            }

            if (pooledConnection.State != ConnectionState.Broken)
                return pooledConnection;

            return DisposeBrokenConnectionAndCreateNewOne(pooledConnection);
        }

        private TDbConnection DisposeBrokenConnectionAndCreateNewOne(TDbConnection pooledConnection)
        {
            pooledConnection?.Close();
            pooledConnection?.Dispose();
            _logger.LogDebug($"broken connection destroyed - type: { _typeName }");

            var connection = Create();
            _logger.LogDebug($"new connection created - type: { _typeName }");

            return connection;
        }
    }
}