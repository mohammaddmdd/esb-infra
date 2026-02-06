using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using Mediator.In.Core.UnBlockBlockAmountForSiagh.Start.Models;


namespace Mediator.In.Core.UnBlockBlockAmountForSiagh.Start
{
    public class Mediator : ISingleFlowMediator
    {

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                logger.LogInformation($"Dispaching UnBlcokRequestModel and BlockRequestModel to block and unblock mediators with transactionId: {inputRequestModel.TransactionId}.");

                dispatcherMessage.SetExtraValue("REQUEST-Mediator.In.Core.UnBlockAmountForSiagh".ToUpper(), UnBlockRequestModel.Create(inputRequestModel).ToSafeJson());

                dispatcherMessage.SetExtraValue("REQUEST-Mediator.In.core.BlockAmountForSiagh".ToUpper(), BlockRequestModel.Create(inputRequestModel).ToSafeJson());

                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}
