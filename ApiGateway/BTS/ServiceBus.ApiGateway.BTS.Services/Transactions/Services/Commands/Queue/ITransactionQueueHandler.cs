using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services.Commands.Queue
{
    public interface ITransactionQueueHandler
    {
        Task<BtmReverseResponse> SendingToQueueWaitForResponse(TransactionToReverse transaction);
    }
}
