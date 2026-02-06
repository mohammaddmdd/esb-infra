using System;
using Dapper;
using System.Data;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ORMProvider.Dapper.Interfaces;

namespace ServiceBus.ORMProvider.Dapper.Models
{
    public abstract class BaseDapper : IBaseDapper
    {
        protected readonly ILogger Logger;
        protected BaseDapper(ILogger logger)
        {
            Logger = logger;
        }

        #region Operators

        public virtual async Task<int> ExecuteAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogTrace($"dapper ExecAsync Timeout:{commandTimeout} - commandType:{commandType}");
            int result;
            try
            {
                result = await connection.ExecuteAsync(command, CalculateDbParams(dbParameters), null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error ExecAsync -- {ex.Message}");
                throw;
            }
            Logger.LogTrace($"dapper ExecAsync {result} rows affected");

            return result;
        }

        public virtual async Task<int> ExecuteAsync(IDbConnection connection, string command, List<object> dbCollection = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogTrace($"dapper ExecAsync Timeout:{commandTimeout} - commandType:{commandType}");
            int result;
            try
            {
                result = await connection.ExecuteAsync(command, dbCollection, null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error ExecAsync -- {ex.Message}");
                throw;
            }
            Logger.LogTrace($"dapper ExecAsync {result} rows affected");

            return result;
        }

        public virtual async Task<int> ExecuteAsyncTransaction(IDbConnection connection, string command, List<object> dbCollection = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogTrace($"dapper ExecuteAsyncTransaction Timeout:{commandTimeout} - commandType:{commandType}");
            int result;
            var tran = connection.BeginTransaction();
            try
            {
                result = await connection.ExecuteAsync(command, dbCollection, null, commandTimeout, commandType);
                tran.Commit();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                Logger.LogError(ex, $"Error ExecuteAsyncTransaction -- {ex.Message}");
                throw;
            }
            Logger.LogTrace($"dapper ExecuteAsyncTransaction {result} rows affected");

            return result;
        }

        public virtual async Task<object> ExecuteScalarAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogTrace($"dapper ExecScalarAsync Timeout:{commandTimeout} - commandType:{commandType}");
            object result;
            try
            {
                result = await connection.ExecuteScalarAsync<object>(command, CalculateDbParams(dbParameters), null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error ExecScalarAsync -- {ex.Message}");
                throw;
            }
            Logger.LogTrace($"dapper ExecScalarAsync res: {result}");

            return result;
        }

        public virtual async Task<object> ExecuteScalarAsync(IDbConnection connection, string command, DynamicParameters dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogTrace($"dapper ExecScalarAsync Timeout:{commandTimeout} - commandType:{commandType}");
            object result;
            try
            {
                result = await connection.ExecuteScalarAsync<object>(command, dbParameters, null, commandTimeout, commandType);
                result = dbParameters.Get<object>(":V_Output");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error ExecScalarAsync -- {ex.Message}");
                throw;
            }
            Logger.LogTrace($"dapper ExecScalarAsync res: {result}");

            return result;
        }

        public virtual async Task<object> QueryAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogTrace($"dapper QueryAsync Timeout:{commandTimeout} - commandType:{commandType}");

            object result;
            try
            {             
                result = await connection.QueryAsync(command, dbParameters, null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error QueryAsync -- {ex.Message}");
                throw;
            }
            Logger.LogTrace($"dapper QueryAsync res: {result}");

            return result;
        }

        #endregion

        #region PrivateMethods

        private DynamicParameters CalculateDbParams(IDictionary<string, object> dbParameters)
        {
            if (dbParameters == null) return null;
            var dbParams = new DynamicParameters();
            foreach (var param in dbParameters)
                dbParams.Add(param.Key, param.Value);
            return dbParams;
        }

        #endregion
    }
}
