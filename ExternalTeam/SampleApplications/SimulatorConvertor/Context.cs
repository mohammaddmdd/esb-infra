using Dapper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SimulatorConvertor
{
    public class Context
    {
        IDbConnection connection;

        public Context()
        {
            connection = new SqlConnection
            {
                ConnectionString = "Data Source=10.100.8.22;Initial Catalog=ServiceProvider-Simulator;Persist Security Info=True;User ID=AppUser;Password=123;MultipleActiveResultSets=True;Max Pool Size=32767;Connection Timeout=120;"
            };
            connection.Open();
        }

        private DynamicParameters CalculateDbParams(IDictionary<string, object> dbParameters)
        {
            if (dbParameters == null) return null;
            var dbParams = new DynamicParameters();
            foreach (var param in dbParameters)
                dbParams.Add(param.Key, param.Value);
            return dbParams;
        }

        public virtual async Task<int> ExecuteAsync(string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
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

        public virtual async Task<T> ExecuteScalarAsync<T>(string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {
            T result;
            try
            {
                result = await connection.ExecuteScalarAsync<T>(command, CalculateDbParams(dbParameters), null, commandTimeout, commandType);
            }
            catch (Exception ex)
            {
                throw;
            }

            return result;
        }

        public virtual async Task<IEnumerable<T>> QueryAsync<T>(string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text)
        {


            try
            {
                var result = await connection.QueryAsync<T>(command, dbParameters, null, commandTimeout, commandType);
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }


        }
    }
}
