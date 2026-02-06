using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Chakad.PodNotify.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.PodNotify.Order.Models.SubModels;

namespace Mediator.Ex.Chakad.PodNotify.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var chequeIssueInput = dispatcherMessage.BodyBytes.ConvertToString()?.JsonDeserialize<ChequeIssueInput>();
               
                var chequeNotifyOutputRequest = OutputRequest.Create(chequeIssueInput?.AccountOwners?.FirstOrDefault()?.AccountOwnerIdCode, chequeIssueInput?.SayadId);
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.MODERNBANKING.SIGNATURECHEQUENOTIFY", chequeNotifyOutputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;

                dispatcherMessage.StatusCode = HttpStatusCode.OK;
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