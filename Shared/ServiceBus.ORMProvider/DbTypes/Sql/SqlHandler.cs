using System;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ORMProvider.Dapper.Interfaces;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ApiGateway.Core.Business.ConnectionPools;

namespace ServiceBus.ORMProvider.DbTypes.Sql
{
    public class SqlHandler : IDbHandler
    {
        private readonly ILogger<SqlHandler> _logger;
        private readonly IDbConnectionFactory _connectionHandler;
        private readonly IDapperHandler _dapperHandler;
        private readonly DbConnectionOptions _dbConnectionOptions;

        public SqlHandler(ILogger<SqlHandler> logger, IDbConnectionFactory connectionHandler, IDapperHandler dapperHandler,
            DbConnectionOptions dbConnectionOptions)
        {
            _logger = logger;
            _connectionHandler = connectionHandler;
            _dapperHandler = dapperHandler;
            _dbConnectionOptions = dbConnectionOptions;
        }

        public async Task<IQueueResponseModel> ProcessAsync(IDbRequestModel requestDb)
        {
            _logger.LogInformation($"Start ProcAsync SqlDbReqBy: {requestDb.OrmType}");

            if (requestDb.OrmType == "dapper" && requestDb.UseInternalConnectionPool)
                return await GetConnectionFromPoolAndExecute(requestDb);

            IQueueResponseModel response = null;
            var watcher = Stopwatch.StartNew();
            try
            {
                switch (requestDb.OrmType)
                {
                    case "dapper" when requestDb.UseSingletonConnection:
                        {
                            response = await GetSingltonConnectionAndExecute(requestDb);
                            break;
                        }
                    case "dapper" when !requestDb.UseSingletonConnection:
                        {
                            response = await GetNewConnectionAndExecute(requestDb);
                            break;
                        }
                }


                if (response == null)
                    throw new NullReferenceException("ExecuteAsync Response Null");

                watcher.Stop();
                response.ProxyResponseTime = watcher.ElapsedMilliseconds;

                _logger.LogInformation($"End ProcAsync SqlDbReq Res:{response.IsSuccess} ResTime: {response.ProxyResponseTime}ms RetryCount:{requestDb.RetryCount}");
            }
            catch (Exception ex)
            {
                watcher.Stop();
                if (ex is ExternalException && !(ex is SqlException))
                {
                    _logger.LogError(ex, $"DbConError ProcAsync SqlDbReq tryCount: {requestDb.RetryCount} of {requestDb.MaxRetryCount} procTime: {watcher.ElapsedMilliseconds}, DbReq: {requestDb.ToJson()}", requestDb);
                    response = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds);
                }
                else
                {
                    _logger.LogError(ex, $"Error ProcAsync SqlDbReq tryCount: {requestDb.RetryCount++} of {requestDb.MaxRetryCount} procTime: {watcher.ElapsedMilliseconds}, DbReq: {requestDb.ToJson()}", requestDb);
                    if (requestDb.RetryCount < requestDb.MaxRetryCount)
                        response = await ProcessAsync(requestDb);
                    else
                        response = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds);
                }
            }

            return response;
        }

        private async Task<IQueueResponseModel> GetConnectionFromPoolAndExecute(IDbRequestModel requestDb)
        {
            _logger.LogInformation($"try to get connection from pool and process dbRequestModel using dapperHandler");

            IQueueResponseModel response = null;
            var watcher = Stopwatch.StartNew();

            var pool = GetPool(requestDb);
            SqlConnection connection = null;
            try
            {
                connection = pool.Get();
                response = await _dapperHandler.RunAsync(connection, requestDb);
                watcher.Stop();
                response.ProxyResponseTime = watcher.ElapsedMilliseconds;

                _logger.LogInformation($"End ProcAsync SqlDbReq using connection pool Res:{response.IsSuccess} ResTime: {response.ProxyResponseTime}ms RetryCount:{requestDb.RetryCount}");

                return response;
            }
            catch (Exception ex)
            {
                watcher.Stop();
                _logger.LogError(ex, $"Error ProcAsync SqlDbReq tryCount: {requestDb.RetryCount++} of {requestDb.MaxRetryCount} procTime: {watcher.ElapsedMilliseconds}, DbReq: {requestDb.ToJson()}", requestDb);
                if (requestDb.RetryCount < requestDb.MaxRetryCount)
                {
                    await Task.Delay(GetConnectionModel(requestDb).DelayBetweenRetryWhenPoolFailToConnectInSeconds * 1000);
                    response = await ProcessAsync(requestDb);
                }
                else
                    response = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds);
            }
            finally
            {
                if (connection != null) pool.Return(connection);
            }

            return response;
        }

        private IDbConnection GetConnection(IDbRequestModel requestDb)
        {
            return _connectionHandler.GetConnection<SqlConnection>(requestDb.DbKind, requestDb.ConnectionName, requestDb.ConnectionString);
        }

        private ConnectionModel<SqlConnection> GetConnectionModel(IDbRequestModel requestDb)
        {
            return _dbConnectionOptions.SqlConnections.Values
               .FirstOrDefault(f => f.Name.Equals(requestDb.ConnectionName, StringComparison.OrdinalIgnoreCase));
        }

        private async Task<IQueueResponseModel> GetNewConnectionAndExecute(IDbRequestModel requestDb)
        {
            _logger.LogInformation($"try to get new connection and process dbRequestModel using dapperHandler");

            using (var connection = GetConnection(requestDb))
            {
                try
                {
                    var response = await _dapperHandler.RunAsync(connection, requestDb);
                    _logger.LogInformation($"dbRequestModel process finished using new connection");
                    return response;

                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        private async Task<IQueueResponseModel> GetSingltonConnectionAndExecute(IDbRequestModel requestDb)
        {
            _logger.LogInformation($"try to singleton connection and process dbRequestModel using dapperHandler");

            return await _dapperHandler.RunAsync(GetSingletonConnection(requestDb), requestDb);
        }

        private IDbConnection GetSingletonConnection(IDbRequestModel requestDb)
        {
            return _connectionHandler.GetSingletonConnection<SqlConnection>($"{requestDb.DbKind}-{requestDb.ConnectionName}", requestDb.DbKind, requestDb.ConnectionName, requestDb.ConnectionString);
        }

        private IConnectionPool<SqlConnection> GetPool(IDbRequestModel requestDb)
        {
            return GetConnectionModel(requestDb).ConnectionPool;
        }

    }
}
