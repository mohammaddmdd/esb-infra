using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace Mediator.In.BillCharge.InquiryTransactionFromDb.Models
{
    public class OutputRequestModel
    {
        public static DbRequestModel Create(string command, string transactionId, DispatcherMessage dispatcherMessage,DbKind dbKind)
        {
            var connectionName = dispatcherMessage.ApiOptions["In-BillCharge-InquiryConnectionName"];
            var connectionTimeout = dispatcherMessage.ApiOptions["In-BillCharge-InquiryConnectionTimeout"];
            var maxTryCount = dispatcherMessage.ApiOptions["In-BillCharge-InquiryMaxTryCount"];
            var useSingleton = dispatcherMessage.ApiOptions["In-BillCharge-GetTrxInfoUseSingletonConnection"];
           
            var dbrequest = DbRequestModel.Create(
                       requestId: dispatcherMessage.RequestId,
                       connectionName: connectionName,
                       timeOut: connectionTimeout.ToSafeInt(),
                       maxRetryCount: maxTryCount.ToSafeInt(),
                       commandText: command,
                       parameters: null,
                       dbKind: dbKind,
                       commandOperator: DbCommandOperator.QueryAsync,
                       useSingletonConnection: useSingleton.ToSafeBool(),
                       commandType: CommandType.Text
                       );
            if (dbKind == DbKind.Sql)
                dbrequest.Parameters = new Dictionary<string, object>() { { "@p_transactionId", transactionId } };
            else if (dbKind == DbKind.Oracle)

                dbrequest.Parameters = new Dictionary<string, object>() { { "p_transactionId", transactionId } };
            else
                throw new MediatorException("InvalidDbType", 0);

            return dbrequest;
        }

    }
}
