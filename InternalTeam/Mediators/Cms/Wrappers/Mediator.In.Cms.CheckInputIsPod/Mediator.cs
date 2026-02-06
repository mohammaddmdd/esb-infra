using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Cms.CheckInputIsPod.Models;
using Mediator.In.Cms.CheckInputIsPod.Validator;

namespace Mediator.In.Cms.CheckInputIsPod
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;

                RequestModel requestModel;
                var cardNumber = dispatcherMessage.GetExtraValue<string>("CardNumber");
                if (!string.IsNullOrEmpty(cardNumber))
                {
                    requestModel = new RequestModel()
                    {
                        CardNumber = cardNumber
                    };
                }
                else
                {
                    requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                }
                RequestValidator.CheckBankNameAndSendRequest(dispatcherMessage, requestModel, logger);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }
    }
}
