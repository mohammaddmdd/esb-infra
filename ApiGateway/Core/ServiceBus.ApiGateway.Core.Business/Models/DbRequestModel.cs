using Dapper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.DbRequest;
using ServiceBus.ApiGateway.Core.Business.Cache;
using System.Reflection.Metadata;
using System;
using System.Collections.Generic;
using System.Data;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class DbRequestModel : IDbRequestModel
    {
        public DbRequestModel(string requestId, string dbKind, string ormType, string connectionName, CommandType commandType, string commandOperator, string commandText, int? timeOut, IDictionary<string, object> parameters, string connectionString, string extraData, int maxRetryCount, bool useSingletonConnection, List<object> paramList, DynamicParameters dynamicParameters = null)
        {
            RequestId = requestId;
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
            UseInternalConnectionPool = !useSingletonConnection;
            DynamicParameters = dynamicParameters;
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
        public string RequestId { get; set; }
        public int RetryCount { get; set; } = 0;
        public int MaxRetryCount { get; set; }
        public bool UseSingletonConnection { get; set; }
        public bool UseInternalConnectionPool { get; set; }
        public List<object> ParamList { get; set; }
        public ExtraInfo ExtraInfo { get; set; }
        public DynamicParameters DynamicParameters { get; set; }

        public override string ToString()
        {
            return $"DbReq DbKind:{DbKind} - OrmType:{OrmType} - {(!string.IsNullOrEmpty(ExtraData) ? $" - ExtraData:{ExtraData}" : "")} - Operator:{CommandOperator} - TimeOut:{TimeOut} ";
        }

        public static DbRequestModel Create(
            string requestId,
            string connectionName,
            int? timeOut,
            string commandText,
            int maxRetryCount,
            IDictionary<string, object> parameters,
            DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsync,
            bool useSingletonConnection = false,
            DbKind dbKind = Enums.DbKind.MySql,
            CommandType commandType = System.Data.CommandType.Text,
            string connectionString = null,
            string extraData = null,
            OrmType ormType = Enums.OrmType.Dapper,
            List<object> paramList = null,
            DynamicParameters dynamicParameters = null
        )
        {
            return new DbRequestModel(
                requestId,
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
                paramList,
                dynamicParameters
            )
            { };
        }

        public static DbRequestModel CreateRequestLog(
            string requestId,
            string connectionName,
            int? timeOut,
            int maxRetryCount,
            DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsync,
            bool useSingletonConnection = false,
            string dbKind = "MySql",
            CommandType commandType = System.Data.CommandType.Text,
            string connectionString = null,
            string extraData = null,
            OrmType ormType = Enums.OrmType.Dapper,
            List<object> paramList = null
        )
        {
            return new DbRequestModel(
                requestId,
                dbKind.ToString(),
                ormType.ToString(),
                connectionName,
                commandType,
                commandOperator.ToString(),
                GetRequestLogCommandText(dbKind),
                timeOut,
                null,
                connectionString,
                extraData,
                maxRetryCount,
                useSingletonConnection,
                paramList
            );
        }

        public static DbRequestModel CreateBatchRequest(
           string requestId,
           string connectionName,
           int? timeOut,
           int maxRetryCount,
           DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsync,
           bool useSingletonConnection = false,
           string commandText = null,
           DbKind dbKind = Enums.DbKind.Oracle,
           CommandType commandType = System.Data.CommandType.Text,
           string connectionString = null,
           string extraData = null,
           OrmType ormType = Enums.OrmType.Dapper,
           List<object> paramList = null
           )
        {
            return new DbRequestModel(
                requestId,
                dbKind.ToString(),
                ormType.ToString(),
                connectionName,
                commandType,
                commandOperator.ToString(),
                 commandText,
                timeOut,
                null,
                connectionString,
                extraData,
                maxRetryCount,
                useSingletonConnection,
                paramList
            );
        }


        public static DbRequestModel CreateEndPointLogs(
         string requestId,
         string connectionName,
         int? timeOut,
         int maxRetryCount,
         DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsync,
         bool useSingletonConnection = true,
         string dbKind = "MySql",
         CommandType commandType = System.Data.CommandType.Text,
         string connectionString = null,
         string extraData = null,
         OrmType ormType = Enums.OrmType.Dapper,
         List<object> paramList = null
        )
        {
            return new DbRequestModel(
                requestId,
                dbKind.ToString(),
                ormType.ToString(),
                connectionName,
                commandType,
                commandOperator.ToString(),
                GetEndPointLogCommandText(dbKind),
                timeOut,
                null,
                connectionString,
                extraData,
                maxRetryCount,
                useSingletonConnection,
                paramList
            );
        }



        public static DbRequestModel CreateRequestCache(
           string requestId,
           string connectionName,
           int? timeOut,
           int maxRetryCount,
           DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsyncList,// ExecuteAsync,
           bool useSingletonConnection = false,
           string dbKind = "Sql",
           CommandType commandType = System.Data.CommandType.Text,
           string connectionString = null,
           string extraData = null,
           OrmType ormType = Enums.OrmType.Dapper,
           List<object> paramList = null
        )
        {

            return new DbRequestModel(
                requestId,
                dbKind.ToString(),
                ormType.ToString(),
                connectionName,
                commandType,
                commandOperator.ToString(),
                GetRequestCacheCommandText(dbKind),
                timeOut,
                null,
                connectionString,
                extraData,
                maxRetryCount,
                useSingletonConnection,
                paramList
            );
        }


        public static DbRequestModel GetRequestCache(
          string requestId,
          string connectionName,
          int? timeOut,
          int maxRetryCount,
          string cacheKey,
          DbCommandOperator commandOperator = DbCommandOperator.QueryAsync,
          bool useSingletonConnection = false,
          string dbKind = "MySql",
          CommandType commandType = System.Data.CommandType.Text,
          string connectionString = null,
          string extraData = null,
          OrmType ormType = Enums.OrmType.Dapper,
          List<object> paramList = null
        )
        {

            return new DbRequestModel(
                requestId,
                dbKind.ToString(),
                ormType.ToString(),
                connectionName,
                commandType,
                commandOperator.ToString(),
                GetLastRequestCacheCommandText(dbKind, cacheKey, DateTime.Now),
                timeOut,
                null,
                connectionString,
                extraData,
                maxRetryCount,
                useSingletonConnection,
                paramList
            );
        }

        public static DbRequestModel GetRequestEndpointCertificate(
         string requestId,
         string connectionName,
         int? timeOut,
         int maxRetryCount,
         DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsync,
         bool useSingletonConnection = false,
         string dbKind = "MySql",
         CommandType commandType = System.Data.CommandType.Text,
         string connectionString = null,
         string extraData = null,
         OrmType ormType = Enums.OrmType.Dapper,
         List<object> paramList = null
     )
        {
            return new DbRequestModel(
                requestId,
                dbKind.ToString(),
                ormType.ToString(),
                connectionName,
                commandType,
                commandOperator.ToString(),
                GetRequestEndpointCertificateCommandText(dbKind),
                timeOut,
                null,
                connectionString,
                extraData,
                maxRetryCount,
                useSingletonConnection,
                paramList
            );
        }

        public static DbRequestModel CreateBatchRequest(
           string requestId,
           string connectionName,
           int? timeOut,
           int maxRetryCount,
           DbCommandOperator commandOperator = DbCommandOperator.ExecuteAsync,
           bool useSingletonConnection = false,
           string commandText = null,
           DbKind dbKind = Enums.DbKind.Oracle,
           CommandType commandType = System.Data.CommandType.Text,
           string connectionString = null,
           string extraData = null,
           OrmType ormType = Enums.OrmType.Dapper,
           List<object> paramList = null,
           IDictionary<string, object> parameters = null
           )
        {
            return new DbRequestModel(
                requestId,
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

        private static string GetRequestEndpointCertificateCommandText(string dbKind)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                    $@"select Certificate, CertificatePassword from dbo.requestendpoints 
                        where id = :id ";
                default:
                    return
                    $@"select top 1 Certificate, CertificatePassword from requestendpoints 
                                    where id = @id ";
            }
        }

        private static string GetRequestLogCommandText(string dbKind)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                        $@"INSERT INTO dbo.RequestLogs
                                        (Id
                                        ,SubscriptionApiId
                                        ,RequestUrl
                                        ,ClientId
                                        ,ResponseDateTime
                                        ,RequestDateTime
                                        ,RequestBody
                                        ,ResponseBody
                                        ,ModuleId
                                        ,ModuleApiId
                                        ,EsbRequestZone
                                        ,RequestIp
                                        ,TotalResponseTime
                                        ,EsbResponseTimes
                                        ,ProxyResponseTimes
                                        ,RequestId
                                        ,IsSuccessStatusCode
                                        ,HttpStatusCode
                                        ,FromCache
                                        ,HttpRequestCallType
                                        ,ProxyIp
                                        ,ProxyEndPointUrl
                                        ,ResponseRsCode)
                                        VALUES
                                        (sys_guid(), :SubscriptionApiId, :RequestUrl, :ClientId, :ResponseDateTime, :RequestDateTime, :RequestBody, :ResponseBody, :ModuleId, :ModuleApiId , :EsbRequestZone, :RequestIp, :TotalResponseTime, :EsbResponseTimes, :ProxyResponseTimes, :RequestId , sys.diutil.bool_to_int(:IsSuccessStatusCode),:HttpStatusCode ,sys.diutil.bool_to_int(:FromCache),:HttpRequestCallType,:ProxyIp,:ProxyEndPointUrl,:ResponseRsCode)";
                default:
                    return
                    $@"INSERT INTO [dbo].[RequestLogs]
                                                ([SubscriptionApiId]
                                                ,[RequestUrl]
                                                ,[ClientId]
                                                ,[ResponseDateTime]
                                                ,[RequestDateTime]
                                                ,[RequestBody]
                                                ,[ResponseBody]
                                                ,[ModuleId]
                                                ,[ModuleApiId]
                                                ,[EsbRequestZone]
                                                ,[RequestIp]
                                                ,[TotalResponseTime]
                                                ,[EsbResponseTimes]
                                                ,[ProxyResponseTimes]
                                                ,[RequestId]
                                                ,[IsSuccessStatusCode]
                                                ,[HttpStatusCode]
                                                ,[FromCache]
                                                ,HttpRequestCallType
                                                ,ProxyIp
                                                ,ProxyEndPointUrl
                                                ,ResponseRsCode)
                                                VALUES
                                                (@SubscriptionApiId ,@RequestUrl ,@ClientId ,@ResponseDateTime ,@RequestDateTime ,@RequestBody ,@ResponseBody ,@ModuleId ,@ModuleApiId ,@EsbRequestZone ,@RequestIp ,@TotalResponseTime ,@EsbResponseTimes ,@ProxyResponseTimes ,@RequestId ,@IsSuccessStatusCode ,@HttpStatusCode ,@FromCache,@HttpRequestCallType,@ProxyIp,@ProxyEndPointUrl,@ResponseRsCode)";

            }
        }

        private static string GetEndPointLogCommandText(string dbKind)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                    $@"INSERT INTO Transaction.EndpointRequestLogs
                                            (Id
                                             ,ResponseDateTime
                                             ,ResponseBody
                                             ,ModuleApiId
                                             ,EsbRequestZone
                                             ,ExecutorZone
                                             ,RequestId
                                             ,HttpStatusCode
                                             ,ClientId
                                             ,RequestBody
                                             ,EndPointId
                                             ,EndPointUrl
                                             ,ModuleSection
                                             ,OperationId
                                             ,StepId
                                             ,StepIndex
                                             ,InsertedDateTime)
                                            VALUES
                                            (sys_guid(), 
                                            :ResponseDateTime, 
                                            :ResponseBody,
                                            :ModuleApiId,
                                            :EsbRequestZone,
                                            :ExecutorZone,
                                            :RequestId,
                                            :HttpStatusCode,
                                            :ClientId ,
                                            :RequestBody,
                                            :EndPointId, 
                                            :EndPointUrl, 
                                            :ModuleSection,
                                            :OperationId,
                                            :StepId,
                                            :StepIndex,
                                            LOCALTIMESTAMP)";
                default:
                    return
                    $@"INSERT INTO [Transaction].[EndpointRequestLogs]
                                            ([ResponseDateTime]
                                             ,[ResponseBody]
                                             ,[ModuleApiId]
                                             ,[EsbRequestZone]
                                             ,[ExecutorZone]
                                             ,[RequestId]
                                             ,[HttpStatusCode]
                                             ,[ClientId]
                                             ,[RequestBody]
                                             ,[EndPointId]
                                             ,[EndPointUrl]
                                             ,[ModuleSection]
                                             ,[OperationId]
                                             ,[StepId]
                                             ,[StepIndex])
                                            VALUES (@ResponseDateTime ,@ResponseBody ,@ModuleApiId ,@EsbRequestZone ,@ExecutorZone ,@RequestId ,@HttpStatusCode ,@ClientId ,@RequestBody ,@EndPointId ,@EndPointUrl ,@ModuleSection ,@OperationId ,@StepId ,@StepIndex)";

            }
        }

        private static string GetRequestCacheCommandText(string dbKind)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                    $@"INSERT INTO dbo.RequestCaches
                                    (Id
                                    ,ModuleApiId
                                    ,ResponseBody
                                    ,RequestId
                                    ,HttpStatusCode
                                    ,RequestBody
                                    ,ExpireDateTime
                                    ,CacheKey
                                    ,ContentType
                                    ,ResponsHeader
                                    ,CreatedAt
                                    ,UpdatedAt
                                    ,CreatedBy
                                    ,UpdatedBy
                                    ,Version
                                    ,IsClientCache)
                                VALUES
                                (sys_guid(),
                                 :ModuleApiId, 
                                 :ResponseBody, 
                                 :RequestId,
                                 :HttpStatusCode, 
                                 :RequestBody,
                                 :ExpireDateTime,
                                 :CacheKey,
                                 :ContentType,
                                 :ResponsHeader,
                                 LOCALTIMESTAMP,
                                 LOCALTIMESTAMP,
                                 1,
                                 1,
                                 1,
                                 sys.diutil.bool_to_int(:IsClientCache))";
                default:
                    return
                    $@"INSERT INTO [RequestCaches]
                                    ([ModuleApiId]
                                    ,[ResponseBody]
                                    ,[RequestId]
                                    ,[HttpStatusCode]
                                    ,[RequestBody]
                                    ,[ExpireDateTime]
                                    ,[CacheKey]
                                    ,[ContentType]
                                    ,[ResponsHeader]
                                    ,[CreatedAt]
                                    ,[UpdatedAt]
                                    ,[CreatedBy]
                                    ,[UpdatedBy]
                                    ,[Version]
                                    ,[IsClientCache])
                                VALUES
                                (@ModuleApiId ,@ResponseBody ,@RequestId ,@HttpStatusCode ,@RequestBody ,@ExpireDateTime ,@CacheKey ,@ContentType ,@ResponsHeader ,getdate() ,getdate() ,1 ,1 ,1 ,@IsClientCache)";

            }
        }

        private static string GetLastRequestCacheCommandText(string dbKind, string cacheKey, DateTime expireDateTime)
        {
            switch (dbKind.ToLower())
            {
                case "oracle":
                    return
                    $@"select * from RequestCaches 
                        where CacheKey = '{cacheKey}' and ExpireDateTime > '{expireDateTime}'
                        and rownum <= 1 order by Id Desc";
                default:
                    return
                    $@"select top 1 * from RequestCaches 
                                    where CacheKey = '{cacheKey}' and ExpireDateTime > '{expireDateTime}' order by Id Desc";
            }
        }
    }
}