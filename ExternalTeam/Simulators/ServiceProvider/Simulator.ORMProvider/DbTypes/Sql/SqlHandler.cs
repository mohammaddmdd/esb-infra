using System;
using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;

namespace Simulator.ORMProvider.DbTypes.Sql
{
    public class SqlHandler : IDbHandler
    {
        private readonly ILogger<SqlHandler> _logger;
        private readonly IDbConnectionFactory _connectionHandler;
        private readonly IDapperHandler _dapperHandler;

        public SqlHandler(ILogger<SqlHandler> logger, IDbConnectionFactory connectionHandler, IDapperHandler dapperHandler)
        {
            _logger = logger;
            _connectionHandler = connectionHandler;
            _dapperHandler = dapperHandler;
        }

        public async Task<object> ProcessAsync(IDbRequestModel requestDb)
        {
            _logger.LogInformation($"Start ProcAsync SqlDbReqBy: {requestDb.OrmType}");
            object response = null;
            var watcher = Stopwatch.StartNew();
            try
            {
                switch (requestDb.OrmType)
                {
                    case "dapper" when requestDb.UseSingletonConnection:
                        {
                            response = await _dapperHandler.RunAsync(GetSingletonConnection(requestDb), requestDb);
                            break;
                        }
                    case "dapper" when !requestDb.UseSingletonConnection:
                        {
                            using (var connection = GetConnection(requestDb))
                            {
                                try
                                {
                                    response = await _dapperHandler.RunAsync(connection, requestDb);
                                }
                                finally
                                {
                                    connection.Close();
                                    connection.Dispose();
                                }
                            }
                            break;
                        }
                }


                if (response == null)
                    throw new NullReferenceException("ExecuteAsync Response Null");

                watcher.Stop();
                //response.ProxyResponseTime = watcher.ElapsedMilliseconds;

                //_logger.LogInformation($"End ProcAsync SqlDbReq Res:{response.IsSuccess} ResTime: {response.ProxyResponseTime}ms RetryCount:{requestDb.RetryCount}");
            }
            catch (Exception ex)
            {
                watcher.Stop();
                if (ex is ExternalException && !(ex is SqlException))
                {
                    _logger.LogError(ex, $"DbConError ProcAsync SqlDbReq tryCount: {requestDb.RetryCount} of {requestDb.MaxRetryCount} procTime: {watcher.ElapsedMilliseconds}, DbReq: {requestDb.ToJson()}", requestDb);
                   // response = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds);
                }
                else
                {
                    _logger.LogError(ex, $"Error ProcAsync SqlDbReq tryCount: {requestDb.RetryCount++} of {requestDb.MaxRetryCount} procTime: {watcher.ElapsedMilliseconds}, DbReq: {requestDb.ToJson()}", requestDb);
                    if (requestDb.RetryCount < requestDb.MaxRetryCount)
                        response = await ProcessAsync(requestDb);
                    //else
                        //response = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds);
                }
            }

            return response;
        }

        private IDbConnection GetSingletonConnection(IDbRequestModel requestDb)
        {
            return  _connectionHandler.GetSingletonConnection<SqlConnection>($"{requestDb.DbKind}-{requestDb.ConnectionName}", requestDb.DbKind, requestDb.ConnectionName, requestDb.ConnectionString);
        }
        private IDbConnection GetConnection(IDbRequestModel requestDb)
        {
            return _connectionHandler.GetConnection<SqlConnection>(requestDb.DbKind, requestDb.ConnectionName, requestDb.ConnectionString);
        }
    }
}
