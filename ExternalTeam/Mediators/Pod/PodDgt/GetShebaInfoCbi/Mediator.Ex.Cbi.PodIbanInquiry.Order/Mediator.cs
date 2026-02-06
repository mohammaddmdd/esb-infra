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
using System.Collections.Generic;
using System.Linq;
using Mediator.Ex.Cbi.PodIbanInquiry.Order.Models;
using Mediator.Ex.Cbi.PodIbanInquiry.Order.Helpers;

namespace Mediator.Ex.Cbi.PodIbanInquiry.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                if (CommonHelper.IsPodIban(dispatcherMessage, inputRequest.Iban))
                {
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.PODDGT.GETSHEBAINFO", OutputRequest.Set(inputRequest).ToJson());
                    dispatcherMessage.SetExtraValue("OriginalKey", inputRequest.OriginalKey);
                }
                else
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Ex.Cbi.AcquirerInquiryIban",StringComparison.OrdinalIgnoreCase));

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
