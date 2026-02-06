using Dapper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ORMProvider.Interfaces;
using System.Data;
using System.Diagnostics;


namespace TransactionManager
{
    public class TransactionHandler
    {
        private readonly ILogger<TransactionHandler> _logger;
        private readonly IInfraCacheService _backendCacheService;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly TransactionManagerConfig _options;
        public TransactionHandler(ILogger<TransactionHandler> logger,
            IInfraCacheService backendCacheService,
            IDataBaseEngineHandler dataBaseEngineHandler,
            TransactionManagerConfig options)
        {
            _logger = logger;
            _backendCacheService = backendCacheService;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _options = options;
        }

        public async Task<TransactionModel> InitTrx(string trxId, string reqId, string reqBody)
        {
            TransactionModel? res = null;
            bool validTrx = false;
            try
            {

                validTrx = await LockTrx(trxId);

                if (!validTrx)
                    return new TransactionModel { State = TransState.InProgress }; //Inprogress

                res = (await GetLastTrx(trxId, reqId)).Body.JsonDeserialize<List<TransactionModel>>().FirstOrDefault();
                if (res == null || res.CouldOpenTrx)
                    await InsertTrx(trxId, reqId, TransState.InProgress, Cryptography.ToSHA1(reqBody));

                if (res == null)
                    res = new TransactionModel { State = TransState.Initiate, TransactionId = trxId };
                else if (res.CouldOpenTrx)
                    res.State = Cryptography.ToSHA1(reqBody) != res.RequestHash ? TransState.DataContradiction : TransState.ReInitiate;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InitTrx");
                throw;
            }
            finally
            {
                if (validTrx)
                    await ReleaseTrxLock(trxId);
            }
            return res;
        }
        public async Task<TransactionModel> GetTrx(string trxId, string reqId)
        {
            TransactionModel? res;
            try
            {
                res = (await GetLastTrx(trxId, reqId)).Body.JsonDeserialize<List<TransactionModel>>().FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InitTrx");
                throw;
            }

            return res;
        }
        public async Task UpdateTrx(string trxId, string reqId, TransState state, string responseBody = "")
        {
            try
            {
                await InsertTrx(trxId, reqId, state, "", responseBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateTrx");
                throw;
            }
        }
        public async Task<bool> LockTrx(string trxId, int? lockTimeout = null)
        {
            return await _backendCacheService.TryAdd($"Tid:{trxId}", lockTimeout.GetValueOrDefault(_options.RedisTimeout));
        }

        public async Task<bool> ReleaseTrxLock(string trxId)
        {
            return await _backendCacheService.DeleteKey($"Tid:{trxId}");
        }



        private async Task<IQueueResponseModel> CallDb(IDbRequestModel dbRequest)
        {
            try
            {
                var stopWatch = Stopwatch.StartNew();
                var response = await _dataBaseEngineHandler.ComputeAsync(dbRequest);
                stopWatch.Stop();

                _logger.LogInformation($"CallDb. Res: {response.IsSuccess}, DbResTime: {stopWatch.ElapsedMilliseconds}ms");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"CallDb");
                throw;
            }
        }
        private async Task<IQueueResponseModel> GetLastTrx(string trxId, string reqId)
        {
            var dbCommand = GetLatestTrxCommand(trxId);

            var dbRequest = DbRequestModel.Create(
               requestId: reqId,
               connectionName: _options.OracleConnectionName,
               timeOut: _options.QueryTimeout,
               maxRetryCount: _options.ExecuteQueryMaxRetryCount,
               commandOperator: DbCommandOperator.QueryAsync,
               useSingletonConnection: _options.UseSingletonDbConnection,
               commandText: dbCommand.Command,
               parameters: dbCommand.DictionaryParameters,
               commandType: CommandType.Text,
               dbKind: DbKind.Oracle,
               paramList: dbCommand.Parameters);

            return await CallDb(dbRequest);
        }
        private async Task<IQueueResponseModel> InsertTrx(string trxId, string reqId, TransState state, string reqHash = "", string responseBody = "")
        {
            var dbCommand = GetInsertCommand(trxId, reqId, state, reqHash, responseBody);
            var dbRequest = DbRequestModel.Create(
               requestId: reqId,
               connectionName: _options.OracleConnectionName,
               timeOut: _options.QueryTimeout,
               maxRetryCount: _options.ExecuteQueryMaxRetryCount,
               commandOperator: DbCommandOperator.ExecuteAsync,
               useSingletonConnection: _options.UseSingletonDbConnection,
               commandText: dbCommand.Command,
               parameters: dbCommand.DictionaryParameters,
               commandType: CommandType.Text,
               dbKind: DbKind.Oracle,
               paramList: dbCommand.Parameters
               );
            return await CallDb(dbRequest);
        }
        private DbRequestCommand GetInsertCommand(string trxId, string reqId, TransState state, string reqHash, string responseBody)
        {
            reqHash = "'" + reqHash + "'";
            if (state != TransState.InProgress)
                reqHash = @$"(select REQUEST_HASH from
                                (select REQUEST_HASH from ""{_options.DbSchema}"".""TRANSACTION"" WHERE TRANSACTION_ID = '{trxId}' and STATE = 0 ORDER BY INSERT_DATE DESC)
                              where ROWNUM = 1 )";
            var query = $@"BEGIN
                           INSERT INTO ""{_options.DbSchema}"".""TRANSACTION""
                            (TRANSACTION_ID, REQUEST_ID, STATE, RESPONSE_BODY, REQUEST_HASH)
                           VALUES 
                            ('{trxId}', '{reqId}', '{(int)state}','{responseBody}',{reqHash} );
                           COMMIT; END;";

            return new DbRequestCommand { Command = query };
        }
        private DbRequestCommand GetLatestTrxCommand(string trxId)
        {
            var query = $@"select * from (SELECT TRANSACTION_ID, REQUEST_ID, STATE, INSERT_DATE, RESPONSE_BODY, REQUEST_HASH
                            FROM ""{_options.DbSchema}"".""TRANSACTION"" 
                            WHERE TRANSACTION_ID = '{trxId}' 
                            ORDER BY INSERT_DATE DESC) 
                            where ROWNUM = 1";

            return new DbRequestCommand
            {
                Command = query
            };
        }

        public class DbRequestCommand
        {
            public string Command { get; set; }
            public DynamicParameters DynamicParameters { get; set; }

            public List<object> Parameters { get; set; }

            public IDictionary<string, object> DictionaryParameters { get; set; }

            public static DbRequestCommand Create(string command, List<object> parameters = null)
            {
                return new DbRequestCommand
                {
                    Command = command,
                    Parameters = parameters
                };
            }

            public static DbRequestCommand Create(string command, IDictionary<string, object> parameters)
            {
                return new DbRequestCommand
                {
                    Command = command,
                    DictionaryParameters = parameters
                };
            }
        }
    }
}