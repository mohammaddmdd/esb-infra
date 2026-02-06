using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using UnitTest.Interfaces;

namespace UnitTest.ORMProvider.Models
{
    public abstract class BaseDapper : IBaseDapper
    {

        #region Operators

        public virtual async Task<int> ExecuteAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            int result;
            try
            {
                result = await connection.ExecuteAsync(command, CalculateDbParams(dbParameters), null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }


        public virtual async Task<int> ExecuteAsync(IDbConnection connection, string command, List<object> dbCollection = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            int result;
            try
            {
                result = await connection.ExecuteAsync(command, dbCollection, null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }


        public virtual async Task<object> ExecuteScalarAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            object result;
            try
            {
                result = await connection.ExecuteScalarAsync<object>(command, CalculateDbParams(dbParameters), null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }

        public virtual async Task<object> QueryAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {

            object result;

            try
            {
                result = await connection.QueryAsync(command, dbParameters, null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                throw;
            }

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
