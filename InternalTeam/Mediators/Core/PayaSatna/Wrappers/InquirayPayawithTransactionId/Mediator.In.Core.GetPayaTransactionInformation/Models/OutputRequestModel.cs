using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using Mediator.In.Core.GetTransactionInformation.Commands;

namespace Mediator.In.Core.GetPayaTransactionInformation.Models
{
    public class OutputRequestModel
    {
        public static DbRequestModel Create(DispatcherMessage dispatcherMessage,InputRequestModel inputRequestModel)
        {
            string param = string.Empty;
            if (!string.IsNullOrEmpty(inputRequestModel.TransactionId))
                param = inputRequestModel.TransactionId;
            else
                param = inputRequestModel.TransactionCode;

            var dbkind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["Paya-GetTrxInfoDbKind"]);
            return DbRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions["Paya-GetTrxInfoConnectionName"],
                timeOut: dispatcherMessage.ApiOptions["Paya-GetTrxInfoTimeOutCommand"].ToSafeInt(),
                maxRetryCount: dispatcherMessage.ApiOptions["Paya-GetTrxInfoMaxRetryCount"].ToSafeInt(),
                commandText: dbkind == DbKind.Sql ? Command.CreateSqlCommandRequest(inputRequestModel) : Command.CreateOracleCommandRequest(inputRequestModel),
                parameters: new Dictionary<string, object>() { { "Param", param } },
                dbKind: dbkind,
                commandOperator: DbCommandOperator.QueryAsync,
                useSingletonConnection: dispatcherMessage.ApiOptions["Paya-GetTrxInfoUseSingletonConnection"].ToSafeBool()
                );
        }
    }
}
