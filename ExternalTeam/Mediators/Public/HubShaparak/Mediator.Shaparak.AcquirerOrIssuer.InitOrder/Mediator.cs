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

namespace Mediator.Shaparak.AcquirerOrIssuer.InitOrder
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var property = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString()).Properties().ToList();
                var panProp = property.FirstOrDefault(x => x.Name.ToLower() == "sourcepan");
                var cardIdProp = property.FirstOrDefault(x => x.Name.ToLower() == "cardid");

                if (panProp == null && cardIdProp == null)
                    throw new MediatorException("Pan/CardIdIsNull", 1038);

                var edqamBins = (dispatcherMessage.ApiOptions["EdqamBins"] ?? string.Empty).SplitString(",");

                if (panProp != null && !string.IsNullOrEmpty(panProp.Value.ToString()) &&
                    (panProp.Value.ToString().StartsWith(dispatcherMessage.ApiOptions["FirstBin"]) ||
                     panProp.Value.ToString().StartsWith(dispatcherMessage.ApiOptions["SecondBin"]) ||
                     edqamBins.Any(x => panProp.Value.ToString().StartsWith(x))))
                {
                    var issuerIndex = dispatcherMessage.MediadtorEndPoints.FindIndex(m => m.Contains("Issuer", StringComparison.OrdinalIgnoreCase));
                    if (issuerIndex != -1)
                        dispatcherMessage.MediatorIndex = issuerIndex;
                }
                else if (cardIdProp != null && !string.IsNullOrEmpty(cardIdProp.Value.ToString()))
                {
                    var autoVerify = true;
                    var autoVerifyProp = property.FirstOrDefault(x => x.Name.ToLower() == "autoverify");
                    if (autoVerifyProp != null)
                        autoVerify = Convert.ToBoolean(autoVerifyProp.Value);

                    if (dispatcherMessage.MediadtorEndPoints.FindIndex(m => m.Contains("CardTransfer", StringComparison.OrdinalIgnoreCase)) != -1 && autoVerify)
                    {
                        var autoverifyIndex = dispatcherMessage.MediadtorEndPoints.FindIndex(m => m.Contains("AutoVerify", StringComparison.OrdinalIgnoreCase));
                        if (autoverifyIndex != -1)
                            dispatcherMessage.MediatorIndex = autoverifyIndex;
                    }
                    else
                    {
                        var acquirerIndex = dispatcherMessage.MediadtorEndPoints.FindIndex(m => m.Contains("Acquirer", StringComparison.OrdinalIgnoreCase));
                        if (acquirerIndex != -1)
                            dispatcherMessage.MediatorIndex = acquirerIndex;
                    }
                }
                else
                    throw new MediatorException("Pan/CardIdIsEmpty", 1038);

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
