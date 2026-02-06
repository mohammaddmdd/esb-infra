using System;
using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using UnitTest.Interfaces;

namespace UnitTest.ORMProvider.Models
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private ConcurrentDictionary<string, Lazy<IDbConnection>> _connections;
        private DateTime _lastDisposeTime = DateTime.Now;
        private readonly object _lifecycleMonitor = new object();
        //private readonly DbConnectionOptions _dbConnectionOptions;
        public DbConnectionFactory(/*DbConnectionOptions dbConnectionOptions*/)
        {
            _connections = new ConcurrentDictionary<string, Lazy<IDbConnection>>();
            //_dbConnectionOptions = dbConnectionOptions;
        }

        public ConcurrentDictionary<string, Lazy<IDbConnection>> Connections
        {
            get => _connections;
            set => _connections = value;
        }

        public IDbConnection GetSingletonConnection<TDbConnection>(string connectionKey, string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new()
        {
            try
            {
                var connection = _connections.GetOrAdd(connectionKey,
                    con => new Lazy<IDbConnection>(() => CreateConnection<TDbConnection>(dbKind, connectionName, connectionString),
                        LazyThreadSafetyMode.ExecutionAndPublication)
                ).Value;


                if (connection.State == ConnectionState.Closed || connection.State == ConnectionState.Broken)
                    throw new Exception("Connection state is not valid");

                return connection;
            }
            catch (Exception ex)
            {
                lock (_lifecycleMonitor)
                {
                    if (_lastDisposeTime.AddMinutes(2) < DateTime.Now)
                    {
                        try
                        {
                            _connections.TryRemove(connectionKey, out var remove);
                            remove.Value.Close();
                            remove.Value.Dispose();
                            _lastDisposeTime = DateTime.Now;
                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
                throw new ExternalException("Can Not Create Db Connection");
            }
        }

        public IDbConnection GetConnection<TDbConnection>(string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new()
        {
            try
            {
                var connection = CreateConnection<TDbConnection>(dbKind, connectionName, connectionString);

                if (connection.State == ConnectionState.Closed)
                    connection.Open();

                return connection;
            }
            catch (Exception ex)
            {
                throw new ExternalException("Can Not Create Db Connection");
            }
        }

        private IDbConnection CreateConnection<TDbConnection>(string dbKind, string connectionName, string connectionString) where TDbConnection : DbConnection, IDbConnection, new()
        {
            try
            {
                string connString;
                switch (dbKind)
                {
                    case "sql":
                        connString = "Data Source=10.100.8.238;Initial Catalog=EsbEndVersion;Persist Security Info=True;User ID=AppUser;Password=123;MultipleActiveResultSets=True;Max Pool Size=32767;Connection Timeout=500;";
                        break;

                    default:
                        connString = connectionString;
                        break;
                }

                if (string.IsNullOrWhiteSpace(connString))
                    throw new NullReferenceException($@"appSetting DbConnection null");

                var connection = new TDbConnection { ConnectionString = connString };
                connection.Open();

                return connection;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
