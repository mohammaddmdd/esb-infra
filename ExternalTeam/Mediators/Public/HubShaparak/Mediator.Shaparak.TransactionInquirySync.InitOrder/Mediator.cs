using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Shaparak.TransactionInquirySync.InitOrder
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var property = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString()).Properties().SingleOrDefault(x => x.Name.ToLower() == "shaparaktid");

                if (property != null && !string.IsNullOrEmpty(property.Value.ToSafeString()))//پذیرندگی
                {
                    var acquirerIndex = dispatcherMessage.MediadtorEndPoints.FindIndex(m => m.Contains("Acquirer", StringComparison.OrdinalIgnoreCase));
                    if (acquirerIndex != -1)
                        dispatcherMessage.MediatorIndex = acquirerIndex;
                }
                else
                {
                    var acquirerIndex = dispatcherMessage.MediadtorEndPoints.FindIndex(m => m.Contains("Issuer", StringComparison.OrdinalIgnoreCase));
                    if (acquirerIndex != -1)
                        dispatcherMessage.MediatorIndex = acquirerIndex;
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
    }
}