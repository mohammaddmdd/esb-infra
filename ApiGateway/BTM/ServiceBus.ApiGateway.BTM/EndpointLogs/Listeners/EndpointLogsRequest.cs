using Dapper;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Data;

namespace ServiceBus.ApiGateway.BTM.EndpointLogs.Listeners
{
    public class EndpointLogsRequest
    {
        public static DynamicParameters create(EndPointLogsModel endpointLogsRequest)
        {
            var endpointLogs = new DynamicParameters();
            endpointLogs.Add("HttpStatusCode", endpointLogsRequest.HttpStatusCode, DbType.Int32);
            endpointLogs.Add("ModuleApiId", endpointLogsRequest.ModuleApiId, DbType.Int32);
            endpointLogs.Add("RequestId", endpointLogsRequest.RequestId, DbType.String);
            endpointLogs.Add("ClientId", endpointLogsRequest.ClientId, DbType.Int32);
            endpointLogs.Add("EsbRequestZone", endpointLogsRequest.RequestZone.Serialize(), DbType.String);
            endpointLogs.Add("ExecutorZone", endpointLogsRequest.ExecutorZone.Serialize(), DbType.String);
            endpointLogs.Add("ResponseDateTime", endpointLogsRequest.ResponseDateTime, DbType.DateTime);
            endpointLogs.Add("EndPointUrl", endpointLogsRequest.EndPointUrl, DbType.String);
            endpointLogs.Add("StepIndex", endpointLogsRequest.StepIndex, DbType.Int32);
            endpointLogs.Add("OperationId", endpointLogsRequest.OperationId, DbType.String);
            endpointLogs.Add("ModuleSection", endpointLogsRequest.ModuleSection, DbType.String);
            endpointLogs.Add("RequestBody", endpointLogsRequest.RequestBody, DbType.String/*, size: 64000*/);
            endpointLogs.Add("ResponseBody", endpointLogsRequest.ResponseBody, DbType.String/*, size: 64000*/);
            endpointLogs.Add("EndPointId", endpointLogsRequest.EndPointId.ToString(), DbType.String);
            endpointLogs.Add("StepId", endpointLogsRequest.StepId.ToString(), DbType.String);

            return endpointLogs;
        }
    }
}
