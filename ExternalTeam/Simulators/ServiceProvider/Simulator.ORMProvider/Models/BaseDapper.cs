using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Interfaces;

namespace Simulator.ORMProvider.Models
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
            Logger.LogInformation($"dapper ExecAsync Timeout:{commandTimeout} - commandType:{commandType}");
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
            Logger.LogInformation($"dapper ExecAsync {result} rows affected");

            return result;
        }


        public virtual async Task<int> ExecuteAsync(IDbConnection connection, string command, List<object> dbCollection = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogInformation($"dapper ExecAsync Timeout:{commandTimeout} - commandType:{commandType}");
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
            Logger.LogInformation($"dapper ExecAsync {result} rows affected");

            return result;
        }


        public virtual async Task<object> ExecuteScalarAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogInformation($"dapper ExecScalarAsync Timeout:{commandTimeout} - commandType:{commandType}");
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
            Logger.LogInformation($"dapper ExecScalarAsync res: {result}");

            return result;
        }

        public virtual async Task<object> QueryAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            Logger.LogInformation($"dapper QueryAsync Timeout:{commandTimeout} - commandType:{commandType}");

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
            Logger.LogInformation($"dapper QueryAsync res: {result}");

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
