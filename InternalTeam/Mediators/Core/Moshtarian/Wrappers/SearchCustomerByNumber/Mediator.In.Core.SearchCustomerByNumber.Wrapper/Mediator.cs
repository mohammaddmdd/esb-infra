using Mediator.In.Core.SearchCustomerByNumber.Wrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.SearchCustomerByNumber.Wrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                if (!string.IsNullOrWhiteSpace(inputRequestModel.CustomerType))
                {
                    //POD
                    logger.LogInformation("POD Mode => Skip Mediator.SearchCustomerByNumber mediator.");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.IsSelfTransfer");
                    return;
                }

                if (!string.IsNullOrWhiteSpace(inputRequestModel.SenderCustomerNumber))
                {
                    //SATNA
                    dispatcherMessage.SetExtraValue("CustomerNumber", inputRequestModel.SenderCustomerNumber);
                }
                else
                {
                    //PAYA
                    dispatcherMessage.SetExtraValue("CustomerNumber", inputRequestModel.CustomerNumber);
                }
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
