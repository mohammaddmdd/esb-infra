using Mediaor.OpenDepositwithInterest;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.OpenDepositwithInterest.Helpers
{
    public static class Validator
    {
        public static async Task CheckTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, RequestObject requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.TransactionId))
            {
                var transactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
                requestModel.TransactionId = transactionId;
            }
            else
            {
                var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(requestModel.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                {
                    throw new MediatorException("Check input TransactionId", rsCode);
                }
            }
        }
    }
}
