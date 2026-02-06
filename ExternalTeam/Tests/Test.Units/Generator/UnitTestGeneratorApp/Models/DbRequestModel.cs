using System.Data;
using UnitTestGeneratorApp.Enums;
using UnitTest.Interfaces;

namespace UnitTestGenerator.DbRequestModel
{
    public class DbRequestModel : IDbRequestModel
    {
        public DbRequestModel(string dbKind, string ormType, string connectionName, CommandType commandType, string commandOperator, string commandText, int? timeOut, IDictionary<string, object> parameters, string connectionString, string extraData, int maxRetryCount, bool useSingletonConnection, List<object> paramList)
        {
            DbKind = dbKind?.ToLower();
            OrmType = ormType?.ToLower();
            ConnectionName = connectionName?.ToLower();
            ConnectionString = connectionString?.ToLower();
            CommandType = commandType;
            CommandOperator = commandOperator?.ToLower();
            CommandText = commandText;
            TimeOut = timeOut;
            Parameters = parameters;
            ExtraData = extraData?.ToLower();
            MaxRetryCount = maxRetryCount;
            UseSingletonConnection = useSingletonConnection;
            ParamList = paramList;
        }

        public string DbKind { get; set; }
        public string OrmType { get; set; }
        public string ConnectionName { get; set; }
        public string ConnectionString { get; set; }
        public CommandType CommandType { get; set; }
        public string CommandOperator { get; set; }
        public string CommandText { get; set; }
        public int? TimeOut { get; set; }
        public IDictionary<string, object> Parameters { get; set; }
        public string ExtraData { get; set; }
        public int RetryCount { get; set; } = 0;
        public int MaxRetryCount { get; set; }
        public bool UseSingletonConnection { get; set; }
        public List<object> ParamList { get; set; }
        public string RequestId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool UseInternalConnectionPool { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override string ToString()
        {
            return $"DbReq DbKind:{DbKind} - OrmType:{OrmType} - {(!string.IsNullOrEmpty(ExtraData) ? $" - ExtraData:{ExtraData}" : "")} - Operator:{CommandOperator} - TimeOut:{TimeOut} ";
        }

        public static DbRequestModel Create(
            string connectionName,
            int? timeOut,
            string commandText,
            int maxRetryCount,
            IDictionary<string, object> parameters,
            DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsync,
            bool useSingletonConnection = false,
            DbKind dbKind = UnitTestGeneratorApp.Enums.DbKind.MySql,
            CommandType commandType = CommandType.Text,
            string connectionString = null,
            string extraData = null,
            OrmType ormType = UnitTestGeneratorApp.Enums.OrmType.Dapper,
            List<object> paramList = null
        )
        {
            return new DbRequestModel(
                dbKind.ToString(),
                ormType.ToString(),
                connectionName,
                commandType,
                commandOperator.ToString(),
                commandText,
                timeOut,
                parameters,
                connectionString,
                extraData,
                maxRetryCount,
                useSingletonConnection,
                paramList
            );
        }
    }
}
