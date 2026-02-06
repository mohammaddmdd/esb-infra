using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
namespace Mediator.Shaparak.GetTransactionInquiryAcquirerOrIssuer
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var index = GetMediatorsIndex(dispatcherMessage);
                var property = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString()).Properties().SingleOrDefault(x => x.Name.ToLower() == "shaparaktid");

                if (property != null && !string.IsNullOrEmpty(property.Value.ToSafeString()))//پذیرندگی
                    for (var i = dispatcherMessage.MediatorNamespaces.Count - 1; i > dispatcherMessage.MediatorIndex; i--)
                    {
                        if (index == i) continue;
                        RefactorDispatcherRequestList(dispatcherMessage, i);
                    }
                else //صادر کنندگی
                    for (var i = dispatcherMessage.MediatorNamespaces.Count - 1; i > dispatcherMessage.MediatorIndex; i--)
                    {
                        if (index != i) continue;
                        RefactorDispatcherRequestList(dispatcherMessage, i);
                    }

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void RefactorDispatcherRequestList(DispatcherMessage dispatcherMessage, int index)
        {
            dispatcherMessage.MediatorNamespaces.RemoveAt(index);
            dispatcherMessage.RequestZones.RemoveAt(index);
            dispatcherMessage.MediadtorEndPoints.RemoveAt(index);
            dispatcherMessage.SkipProviderErrors.RemoveAt(index);
            dispatcherMessage.MediatorRegexs.RemoveAt(index);
            dispatcherMessage.Irreversibles.RemoveAt(index);
            dispatcherMessage.RequestTimeouts.RemoveAt(index);
        }

        private int GetMediatorsIndex(DispatcherMessage dispatcherMessage)
        {
            if (dispatcherMessage.MediatorNamespaces.Any(a => a.Contains("TransactionInquiry")))
                return dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Shaparak.TransactionInquirySyncAcquirer", StringComparison.OrdinalIgnoreCase));

            throw new Exception("Mediator.Shaparak.TransactionInquirySyncAcquirer Not Found in Api Step");
        }
    }
}
