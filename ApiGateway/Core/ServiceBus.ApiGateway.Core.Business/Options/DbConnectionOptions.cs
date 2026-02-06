using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using Apache.NMS.ActiveMQ;
using MySql.Data.MySqlClient;
using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.Core.Business.ConnectionPools;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class DbConnectionOptions
    {
        public int SleepRetryConnectionTime { get; set; }
        public Dictionary<string, ConnectionModel<SqlConnection>> SqlConnections { get; set; }
        public Dictionary<string, ConnectionModel<MySqlConnection>> MySqlConnections { get; set; }
        public Dictionary<string, ConnectionModel<OracleConnection>> OracleConnections { get; set; }

        public void DecodeConnectionStrings(ConectionStringDecoderEncoderDecoder decoder, string key)
        {
            foreach (var item in SqlConnections.Values)
            {
                item.ConnectionString = decoder.Decode(item.ConnectionString, key);
            }

            foreach (var item in MySqlConnections.Values)
            {
                item.ConnectionString = decoder.Decode(item.ConnectionString, key);
            }

            foreach (var item in OracleConnections.Values)
            {
                item.ConnectionString = decoder.Decode(item.ConnectionString, key);
            }

            //SqlConnections?.ForEach(connection => connection.ConnectionString = decoder.Decode(connection.ConnectionString, key));
            //MySqlConnections?.ForEach(connection => connection.ConnectionString = decoder.Decode(connection.ConnectionString, key));
            //OracleConnections?.ForEach(connection => connection.ConnectionString = decoder.Decode(connection.ConnectionString, key));
        }

        public void Set(DbConnectionOptions dbConnectionOptions)
        {
            SleepRetryConnectionTime = dbConnectionOptions.SleepRetryConnectionTime;
            SqlConnections = dbConnectionOptions.SqlConnections;
            MySqlConnections = dbConnectionOptions.MySqlConnections;
            OracleConnections = dbConnectionOptions.OracleConnections;
        }
    }

    public class ConnectionModel<T>
    {
        public string Name { get; set; }
        public string ConnectionString { get; set; }
        public int ConnectionPoolMaxSize { get; set; }
        public int HealthCheckStartTimeInSeconds { get; set; }
        public int HealthCheckPeriodTimeInSeconds { get; set; }
        public bool InitPoolAtStartup { get; set; }
        public int DelayBetweenRetryWhenPoolFailToConnectInSeconds { get; set; }
        public IConnectionPool<T> ConnectionPool { get; set; }
    }

}
