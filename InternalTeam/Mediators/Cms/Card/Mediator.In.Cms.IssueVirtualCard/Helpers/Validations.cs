using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Cms.IssueVirtualCard.Helpers
{
    internal class Validations
    {
        public static async Task CheckTransactionIdFormat(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string transactioId)
        {
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(transactioId, dispatcherMessage.Client);
            if (!success)
                throw new MediatorException("InValidTransactionId", 1038, new List<ErrorItem> { new ErrorItem { Code = rsCode, Desc = "", ParamName = "TransactionId" } });
        }
    }
}
