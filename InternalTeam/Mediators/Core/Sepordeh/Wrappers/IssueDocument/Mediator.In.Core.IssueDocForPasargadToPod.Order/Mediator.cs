using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using Mediator.In.Core.IssueDocForPasargadToPod.Order.Models;
using Mediator.In.Core.IssueDocForPasargadToPod.Order.Helper;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Order
{
    internal class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var mainInput = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                
                ValidationHelper.HeaderValidation(dispatcherMessage);
                ValidationHelper.DetailTypeValidation(mainInput);

                var accountMapping = dispatcherMessage.GetConfig("ESB-In-TransferAccountMap");
                if (string.IsNullOrEmpty(accountMapping))
                    throw new MediatorException("AccountMapConfigIsEmpty", 0);

                var transitionalData = accountMapping.JsonDeserialize<TransferTypeMapping>();
                var transferType = dispatcherMessage.GetConfig("ESB-In-TransferType"); 


                ValidationHelper.ProperityValidationBasedOnTransferType(transferType, mainInput);

                OutputValueHelper.OutputValueBasedOnTransferType(dispatcherMessage, mainInput, transitionalData, logger,transferType);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.FlowState = true;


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
