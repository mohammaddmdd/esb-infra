using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.Cms.HotCard.Models;
namespace Mediator.In.Cms.HotCard.Helpers
{
    public static class Validator
    {
        public static async Task RequestValidation(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel model)
        {
            
                var (success, rsCode) = await requestManager.CheckTransactionIdFormat(model.TransactionId, dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException("InvalidTrxFormat", rsCode);
           
        }
    }
}
