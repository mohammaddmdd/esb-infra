using Dapper;
using System.Data;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ServiceBus.ORMProvider.Dapper.Interfaces
{
    public interface IBaseDapper
    {
        Task<int> ExecuteAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text);
        Task<object> ExecuteScalarAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text);
        Task<object> QueryAsync(IDbConnection connection, string command, IDictionary<string, object> dbParameters = null, int? commandTimeout = null, CommandType commandType = CommandType.Text);
        Task<int> ExecuteAsync(IDbConnection connection, string command, List<object> dbCollection = null, int? commandTimeout = null, CommandType commandType = CommandType.Text);
        Task<object> ExecuteScalarAsync(IDbConnection connection, string command, DynamicParameters dbCollection = null, int? commandTimeout = null, CommandType commandType = CommandType.Text);
        Task<int> ExecuteAsyncTransaction(IDbConnection connection, string command, List<object> dbCollection = null, int? commandTimeout = null, CommandType commandType = CommandType.Text); 

    }
}
