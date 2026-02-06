using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Pichak.IssueChequeStart
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reqModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (reqModel.IsBadRequest())
                    throw new MediatorException("Request Not Valid", 1038);

                reqModel.IdentificationNumbersigners = reqModel?.IdentificationNumbersigners?.Distinct().ToList();

                dispatcherMessage.SetExtraValue("SearchChequeRequest", SearchChequeRequest.Set(reqModel).ToJson());
                dispatcherMessage.SetExtraValue("IssueChequeRequest", reqModel.ToJson());
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";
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
