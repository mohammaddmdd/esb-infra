using Dapper;
using System.Data;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest
{
    public interface IDbRequestModel
    {
        string DbKind { get; set; }
        string OrmType { get; set; }
        string ConnectionName { get; set; }
        string ConnectionString { get; set; }
        CommandType CommandType { get; set; }
        string CommandOperator { get; set; }
        string CommandText { get; set; }
        int? TimeOut { get; set; }
        IDictionary<string, object> Parameters { get; set; }
        string RequestId { get; set; }
        int RetryCount { get; set; }
        int MaxRetryCount { get; set; }
        bool UseSingletonConnection { get; set; }
        bool UseInternalConnectionPool { get; set; }
        List<object> ParamList { get; set; }
        DynamicParameters DynamicParameters { get; set; }
    }
}
