using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Core.CalculatePayaCommissionAndSendDateTime.CommonHelper
{
    public class Validator
    {
        public static async Task ValidateTransactionId(IRequestManager requestManager, DispatcherMessage dispatcherMessage, string transactionId)
        {
            var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(transactionId, dispatcherMessage.Client);
            if (!isSuccess)
                throw new MediatorException("Invalid transaction id format", rsCode);
        }

    }
}
