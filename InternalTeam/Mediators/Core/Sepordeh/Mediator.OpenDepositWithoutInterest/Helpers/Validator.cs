using Mediator.OpenDepositWithoutInterest.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.OpenDepositWithoutInterest.Helpers
{
    public static class Validator
    {
        public static async Task CheckTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequest)
        {
            if (string.IsNullOrEmpty(inputRequest.TransactionId))
            {
                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check BTS", getTran.RsCode);
                else
                    inputRequest.TransactionId = getTran.TransactionId;
            }
            else
            {
                var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                {
                    throw new MediatorException("Check input TransactionId", rsCode);
                }
            }
        }
    }
}
