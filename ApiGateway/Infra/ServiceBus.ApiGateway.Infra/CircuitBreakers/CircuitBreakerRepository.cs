using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using ServiceBus.ORMProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers
{
    public class CircuitBreakerRepository : ICircuitBreakerRepository
    {
        #region properties & constructors
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly ILogger _logger;

        public CircuitBreakerRepository(IDataBaseEngineHandler dataBaseEngineHandler,
            ILogger<CircuitBreakerRepository> logger)
        {
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _logger = logger;
        }

        #endregion

        public async Task AddHistory(List<ApiCircuitBreaker> circuitBreakers)
        {
            try
            {
                if (circuitBreakers.Count == 0)
                    return;

                var @params = new List<object>();
                circuitBreakers.ForEach(circuit =>
                {
                    @params.Add(
                        new CircuitbreakeStateChangeHistory()
                        {
                            CircuiteId = circuit.Id,
                            CircuitState = ExtractStateName(circuit),
                            LastChangeState = circuit.LastUpdateDateTime,
                            ReporterNodeId = circuit.ReporterNodeId,
                            FailureContent = circuit.FailureContent,
                            FailureCode = circuit.FailureCode,
                            circuitBreakerStateChanger = circuit.CircuitBreakerStateChanger,
                            CircuitBreaker = circuit.GetSummary(),
                        });
                }); 
                var command = BuildHistoryCommand(@params, circuitBreakers[0].UseConnectionPool);
                _ = await _dataBaseEngineHandler.ComputeAsync(command);
            }
            catch (Exception ex)
            {
                var circuitIds = string.Concat(circuitBreakers.Select(circuit => circuit.Id), ",");
                _logger.LogError(ex, $"Cand NOT add circuitHistories - circuiteId :{circuitIds} - {ex.Message}.");
            }

        }
        
        public async Task AddState(ApiCircuitBreaker circuitBreaker)
        {
            await RemoveState(circuitBreaker);

            try
            {
                var @params = new List<object>() { new CurrentCircuitBreakerState()
                {
                    CircuitId = circuitBreaker.Id,
                    LastUpdateDateTime = circuitBreaker.LastUpdateDateTime,
                    ReporterNodeId = circuitBreaker.ReporterNodeId,
                    CreationDateTime = circuitBreaker.CreationDateTime,
                    CircuitState = ExtractStateName(circuitBreaker),
                    FailureCode= circuitBreaker.FailureCode,
                    FailureContent= circuitBreaker.FailureContent,
                    BrokenMediator = circuitBreaker.BrokenMediator,
                    circuitBreakerStateChanger = circuitBreaker.CircuitBreakerStateChanger
                }};
                var command = BuildStateCommand(@params, circuitBreaker.UseConnectionPool);
                _ = await _dataBaseEngineHandler.ComputeAsync(command);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Cand NOT Add circuitState - circuiteId :{circuitBreaker.Id} - {ex.Message}.");
            }
        }

        public async Task<bool> RemoveState(ApiCircuitBreaker circuitBreaker)
        {
            return await Remove(circuitBreaker.Id, circuitBreaker.UseConnectionPool);
        }

        public async Task<bool> RemoveState(string circuitId, bool useConnectionPool)
        {
            return await Remove(circuitId, useConnectionPool);
        }

        #region private methods

        private async Task<bool> Remove(string circuitId, bool useConnectionPool)
        {
            try
            {
                var @params = new List<object>();
                @params.Add(new { CircuitId = circuitId });

                var command = BuildRemoveStateCommand(@params, useConnectionPool);
                _ = await _dataBaseEngineHandler.ComputeAsync(command);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Cand NOT remove circuitState - circuiteId :{circuitId} - {ex.Message}.");
                return false;
            }
        }

        private static string ExtractStateName(ApiCircuitBreaker circuitBreaker)
        {
            return circuitBreaker.CircuitState.GetType().Name.Replace("CircuitState", "");
        }

        private DbRequestModel BuildHistoryCommand(List<object> paramList, bool useConnectionPool)
        {
            //StringBuilder commandBuilder = new StringBuilder($@"INSERT INTO [dbo].[CircuitbreakeStateChangeHistorys]
            //                    ([CircuiteId],[CircuitState],[LastChangeState],[ReporterNodeId],[CircuitBreaker],[FailureCode],[FailureContent], [circuitBreakerStateChanger])
            //                    VALUES");

            //for (int i = 0; i < paramList.Count; i++)
            //    commandBuilder.Append($@"(@CircuiteId,
            //                    @CircuitState, 
            //                    @LastChangeState,
            //                    @ReporterNodeId,
            //                    @CircuitBreaker,
            //                    @FailureCode, 
            //                    @FailureContent, 
            //                    @circuitBreakerStateChanger),");

            //var command = commandBuilder.ToString();
            //command = command.Remove(command.Length - 1);
            //command += ";";

            //.Remove()

            return new DbRequestModel(
                null,
                SystemSettings.RequestManagerOptions.DbType,//DbKind.Sql.ToString(),
                OrmType.Dapper.ToString(),
                "ESBDB",
                CommandType.Text,
                DbCommandOperator.ExecuteAsyncList.ToString(),
                GetBuildHistoryCommandText(SystemSettings.RequestManagerOptions.DbType),
                120,
                null,
                null,
                null,
                2,
                useSingletonConnection: !useConnectionPool,
                paramList
              )
            { UseInternalConnectionPool = useConnectionPool };
        }

        private string GetBuildHistoryCommandText(string dbKind)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                    $@"INSERT INTO dbo.CircuitbreakeStateChangeHistorys
                    (CircuiteId,CircuitState,LastChangeState,ReporterNodeId,CircuitBreaker,FailureCode,FailureContent, circuitBreakerStateChanger)
                    VALUES
                    (:CircuiteId, :CircuitState , :LastChangeState, :ReporterNodeId ,:CircuitBreaker,:FailureCode, :FailureContent, :circuitBreakerStateChanger)";
                default:
                    return
                    $@"INSERT INTO [dbo].[CircuitbreakeStateChangeHistorys]
                    ([CircuiteId],[CircuitState],[LastChangeState],[ReporterNodeId],[CircuitBreaker],[FailureCode],[FailureContent], [circuitBreakerStateChanger])
                    VALUES
                    (@CircuiteId, @CircuitState ,@LastChangeState, @ReporterNodeId ,@CircuitBreaker,@FailureCode, @FailureContent, @circuitBreakerStateChanger)";
            }
        }

        private DbRequestModel BuildStateCommand(List<object> paramList, bool useConnectionPool)
        {
            return new DbRequestModel(
                null,
                SystemSettings.RequestManagerOptions.DbType, //DbKind.Sql.ToString(),
                OrmType.Dapper.ToString(),
                "ESBDB",
                CommandType.Text,
                DbCommandOperator.ExecuteAsyncList.ToString(),
                GetBuildStateCommandText(SystemSettings.RequestManagerOptions.DbType),
                120,
                null,
                null,
                null,
                2,
                useSingletonConnection: !useConnectionPool,
                paramList
            )
            { UseInternalConnectionPool = useConnectionPool };
        }

        private string GetBuildStateCommandText(string dbKind)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                    $@"INSERT INTO dbo.CurrentCircuitBreakerStates
                    (CircuitId,LastUpdateDateTime,ReporterNodeId,CreationDateTime, CircuitState, FailureCode, FailureContent, BrokenMediator, circuitBreakerStateChanger)
                    VALUES
                    (:CircuitId ,TO_DATE(TO_CHAR(:LastUpdateDateTime,'YYYY-MM-DD HH24:MI:SS'), 'YYYY-MM-DD HH24:MI:SS'), :ReporterNodeId , TO_DATE(TO_CHAR(:CreationDateTime,'YYYY-MM-DD HH24:MI:SS'), 'YYYY-MM-DD HH24:MI:SS'), :CircuitState, :FailureCode, :FailureContent, :BrokenMediator, :circuitBreakerStateChanger)";
                default:
                    return
                    $@"INSERT INTO [dbo].[CurrentCircuitBreakerStates]
                    ([CircuitId],[LastUpdateDateTime],[ReporterNodeId],[CreationDateTime], [CircuitState], [FailureCode], [FailureContent], [BrokenMediator], [circuitBreakerStateChanger])
                    VALUES
                    (@CircuitId ,@LastUpdateDateTime, @ReporterNodeId ,@CreationDateTime, @CircuitState, @FailureCode, @FailureContent, @BrokenMediator, @circuitBreakerStateChanger)";
            }
        }


        private DbRequestModel BuildRemoveStateCommand(List<object> paramList, bool useConnectionPool)
        {
            return new DbRequestModel(
               null,
               SystemSettings.RequestManagerOptions.DbType, //DbKind.Sql.ToString(),
               OrmType.Dapper.ToString(),
               "ESBDB",
               CommandType.Text,
               DbCommandOperator.ExecuteAsyncList.ToString(),
               GetBuildRemoveStateCommandText(SystemSettings.RequestManagerOptions.DbType),
               120,
               null,
               null,
               null,
               2,
               useSingletonConnection: !useConnectionPool,
               paramList
            )
            { UseInternalConnectionPool = useConnectionPool };
        }

        private string GetBuildRemoveStateCommandText(string dbKind)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                      $@"DELETE FROM dbo.CurrentCircuitBreakerStates
                       WHERE CircuitId = :CircuitId";
                default:
                    return
                      $@"DELETE FROM [dbo].[CurrentCircuitBreakerStates]
                       WHERE [CircuitId] = @CircuitId";
            }
        }

        #endregion
    }
}
