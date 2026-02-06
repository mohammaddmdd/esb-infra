using System;
using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;

namespace Simulator.Shared.Interfaces
{
    public interface IDbConnectionFactory
    {
        ConcurrentDictionary<string, Lazy<IDbConnection>> Connections { get; set; }

        IDbConnection GetSingletonConnection<TDbConnection>(string connectionKey, string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new();
        IDbConnection GetConnection<TDbConnection>(string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new();
    }
}
