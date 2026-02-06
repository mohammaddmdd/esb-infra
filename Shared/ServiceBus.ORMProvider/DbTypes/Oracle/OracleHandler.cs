using System;
using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ORMProvider.Dapper.Interfaces;
using ServiceBus.ORMProvider.Interfaces;

namespace ServiceBus.ORMProvider.DbTypes.Oracle
{
    public class OracleHandler : IDbHandler
    {
        private readonly ILogger<OracleHandler> _logger;
        private readonly IDbConnectionFactory _connectionHandler;
        private readonly IDapperHandler _dapperHandler;

        public OracleHandler(ILogger<OracleHandler> logger, IDbConnectionFactory connectionHandler, IDapperHandler dapperHandler)
        {
            _logger = logger;
            _connectionHandler = connectionHandler;
            _dapperHandler = dapperHandler;
        }

        public async Task<IQueueResponseModel> ProcessAsync(IDbRequestModel requestDb)
        {
            _logger.LogTrace($"Start ProcAsync OracleDbReqBy: {requestDb.OrmType}");
            IQueueResponseModel response = null;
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
                response.ProxyResponseTime = watcher.ElapsedMilliseconds;

                _logger.LogTrace($"End ProcAsync OracleDbReq Res:{response.IsSuccess} ResTime: {response.ProxyResponseTime}ms RetryCount:{requestDb.RetryCount}");
            }
            catch (Exception ex)
            {
                watcher.Stop();
                if (ex is ExternalException && !(ex is OracleException))
                {
                    _logger.LogError(ex, $"DbConError ProcAsync OracleDbReq tryCount: {requestDb.RetryCount} of {requestDb.MaxRetryCount} procTime: {watcher.ElapsedMilliseconds}, DbReq: {requestDb.ToJson()}", requestDb);
                    response = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds);
                }
                else
                {
                    _logger.LogError(ex, $"Error ProcAsync OracleDbReq tryCount: {requestDb.RetryCount++} of {requestDb.MaxRetryCount} procTime: {watcher.ElapsedMilliseconds}, DbReq: {requestDb.ToJson()}", requestDb);
                    if (requestDb.RetryCount < requestDb.MaxRetryCount)
                        response = await ProcessAsync(requestDb);
                    else
                        response = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds);
                }
            }

            return response;
        }

        private IDbConnection GetSingletonConnection(IDbRequestModel requestDb)
        {
            //var conn = new OracleConnection("");
            return _connectionHandler.GetSingletonConnection<OracleConnection>($"{requestDb.DbKind}-{requestDb.ConnectionName}", requestDb.DbKind, requestDb.ConnectionName, requestDb.ConnectionString);
        }
        private IDbConnection GetConnection(IDbRequestModel requestDb)
        {
            return _connectionHandler.GetConnection<OracleConnection>(requestDb.DbKind, requestDb.ConnectionName, requestDb.ConnectionString);
        }
    }
}