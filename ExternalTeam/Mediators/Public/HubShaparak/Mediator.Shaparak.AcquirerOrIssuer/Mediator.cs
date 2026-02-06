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
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Shaparak.AcquirerOrIssuer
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
                    throw new MediatorException("pan/cardId is null", 1038);

                var edqamBins = dispatcherMessage.ApiOptions["EdqamBins"].SplitString(",");
                
                if (panProp != null && !string.IsNullOrEmpty(panProp.Value.ToString()) &&
                    (panProp.Value.ToString().StartsWith(dispatcherMessage.ApiOptions["FirstBin"]) ||
                     panProp.Value.ToString().StartsWith(dispatcherMessage.ApiOptions["SecondBin"]) ||
                     edqamBins.Any(x => panProp.Value.ToString().StartsWith(x))))
                {
                    var indexList = GetMediatorsIndex(dispatcherMessage, BankBinStatus.Issuer, property);

                    for (var i = dispatcherMessage.MediatorNamespaces.Count - 1; i > dispatcherMessage.MediatorIndex; i--)
                    {
                        if (!indexList.Contains(i)) continue;
                        RefactorDispatcherRequestList(dispatcherMessage, i);
                    }
                }
                else if (cardIdProp != null && !string.IsNullOrEmpty(cardIdProp.Value.ToString()))
                {
                    var indexList = GetMediatorsIndex(dispatcherMessage, BankBinStatus.Acquirer, property);

                    for (var i = dispatcherMessage.MediatorNamespaces.Count - 1; i > dispatcherMessage.MediatorIndex; i--)
                    {
                        if (indexList.Contains(i)) continue;
                        RefactorDispatcherRequestList(dispatcherMessage, i);
                    }
                }
                else
                    throw new MediatorException("pan/cardId is Empty", 1038);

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

        private List<int> GetMediatorsIndex(DispatcherMessage dispatcherMessage, BankBinStatus bankBinStatus, List<JProperty> props)
        {
            int GetMediatorIndex(string name)
            {
                return dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(name, StringComparison.OrdinalIgnoreCase));
            }

            var mediatorIndexes = new List<int>();

            if (dispatcherMessage.MediatorNamespaces.Any(a => a.Contains("CardHolder")))
                mediatorIndexes.Add(GetMediatorIndex("Mediator.Shaparak.CardHolderInquirySyncAcquirer"));
            else if (dispatcherMessage.MediatorNamespaces.Any(a => a.Contains("CardTransfer")))
            {
                mediatorIndexes.Add(GetMediatorIndex("Mediator.Shaparak.CardTransferSyncAcquirer"));

                if (bankBinStatus == BankBinStatus.Issuer)
                {
                    mediatorIndexes.Add(GetMediatorIndex("Mediator.Shaparak.TransferConfirmationSyncAcquirer"));
                }
                else
                {
                    var autoVerify = true;
                    var autoVerifyProp = props.FirstOrDefault(x => x.Name.ToLower() == "autoverify");
                    if (autoVerifyProp != null)
                        autoVerify = Convert.ToBoolean(autoVerifyProp.Value);
                    if (autoVerify)
                        mediatorIndexes.Add(GetMediatorIndex("Mediator.Shaparak.TransferConfirmationSyncAcquirer"));
                }
            }
            else
                throw new Exception("CardHolder or CardTransfer Not Found in Api Step");
            return mediatorIndexes;
        }
    }

    public enum BankBinStatus
    {
        Issuer, Acquirer
    }
}
