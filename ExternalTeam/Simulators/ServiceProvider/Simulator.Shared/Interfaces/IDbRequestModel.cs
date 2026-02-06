using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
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
        int RetryCount { get; set; }
        int MaxRetryCount { get; set; }
        bool UseSingletonConnection { get; set; }
        List<object> ParamList { get; set; }
    }
}
