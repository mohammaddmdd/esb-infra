using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.In.Core.InquiryBatchPod.Commands;

namespace Mediator.In.Core.InquiryBatchPod.Models
{
    public class OutputRequestModel
    {
        public static DbRequestModel CreateRequestModel(InputRequestModel inputRequestModel,DispatcherMessage dispatcherMessage)
        {
            string connectionName = dispatcherMessage.ApiOptions["GetTrxInfoConnectionName"];
            int timeOut = dispatcherMessage.ApiOptions["GetTrxInfoTimeOutCommand"].ToSafeInt();
            int maxTryCount = dispatcherMessage.ApiOptions["GetTrxInfoMaxRetryCount"].ToSafeInt();
            DbKind dbkind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["GetTrxInfoDbKind"]);
            bool useSingletonConnection = dispatcherMessage.ApiOptions["GetTrxInfoUseSingletonConnection"].ToSafeBool();

           

           return DbRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: connectionName,
                timeOut: timeOut,
                maxRetryCount: maxTryCount,
                commandText: dbkind == DbKind.Sql ? Command.CreateSqlCommandRequest() : Command.CreateOracleCommandRequest(inputRequestModel.TransactionIdList),
                parameters:null,
                dbKind: dbkind,
                commandOperator: DbCommandOperator.QueryAsync,
                useSingletonConnection: useSingletonConnection
                );
        }
    }
}
