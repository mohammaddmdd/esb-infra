using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.InquiryCheque.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inquiryCheque = body.JsonDeserialize<InquiryChequeRequestModel>();

                if (string.IsNullOrEmpty(inquiryCheque.CustomerNumber) && string.IsNullOrEmpty(inquiryCheque.NationalId))
                    throw new MediatorException("CustomerNumber or NationalId must have value", 1038);

                if (!string.IsNullOrEmpty(inquiryCheque.CustomerNumber))
                {
                    dispatcherMessage.SetExtraValue("CustomerNumber", inquiryCheque.CustomerNumber);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.SearchCustomerByNumber");
                }
                else
                    dispatcherMessage.SetExtraValue("NationalId", inquiryCheque.NationalId);

                dispatcherMessage.SetExtraValue("InquiryChequeRequest", body);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                throw new MediatorException(ex.Message, ex.RsCode);

            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }

        }
    }
}
