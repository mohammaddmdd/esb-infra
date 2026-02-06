using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Mediator.In.Core.GroupPaymentInquiryFromCore.Commands;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.GroupPaymentInquiryFromCore.Models
{
    public class OutputRequestModel
    {
        public static DbRequestModel Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {

            return DbRequestModel.Create(
                     requestId: dispatcherMessage.RequestId,
                     connectionName: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoFromCoreConnectionName"],
                     timeOut: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoTimeOutCommand"].ToSafeInt(),
                     maxRetryCount: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoMaxRetryCount"].ToSafeInt(),
                     commandText:  Command.CreateCommand(inputRequestModel),
                     parameters: new Dictionary<string, object>() { { "p_transactionId", inputRequestModel.TransactionId },
                      { "p_lineNumber", inputRequestModel.LineNumber.ToSafeString() } ,
                      { "p_firstIndex", inputRequestModel.FirstIndex.ToSafeString() },
                      { "p_lastIndex", inputRequestModel.LastIndex.ToSafeString() } },
                     dbKind: (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentInquiryFromCoreDbKind"]),
                     commandOperator: DbCommandOperator.QueryAsync,
                     useSingletonConnection: dispatcherMessage.ApiOptions["In-Core-GetTrxInfoUseSingletonConnection"].ToSafeBool()
                     );
        }
    }
}
