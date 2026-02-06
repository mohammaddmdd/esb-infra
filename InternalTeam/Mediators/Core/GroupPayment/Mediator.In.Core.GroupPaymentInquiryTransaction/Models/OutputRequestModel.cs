using Mediator.In.Core.GroupPaymentInquiryTransaction.Commands;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace Mediator.In.Core.GroupPaymentInquiryTransaction.Models
{
    public class OutputRequestModel
    {
        public static DbRequestModel Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage , ILogger logger)
        {
            var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["In-Core-GetTrxInfoDbKind"]);
            return DbRequestModel.Create(
                    requestId: dispatcherMessage.RequestId,
                    connectionName: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoConnectionName"],
                    timeOut: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoTimeOutCommand"].ToSafeInt(),
                    maxRetryCount: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoMaxRetryCount"].ToSafeInt(),
                    commandText: dbKind == DbKind.Sql? Command.CreateSqlCommandRequest() : Command.CreateOracleCommandRequest(),
                    parameters: new Dictionary<string, object>() { {"p_transactionId", inputRequestModel.TransactionId } },
                    dbKind: dbKind,
                    commandOperator: DbCommandOperator.QueryAsync,
                    useSingletonConnection: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoUseSingletonConnection"].ToSafeBool()
                    );
        }
    }
}
