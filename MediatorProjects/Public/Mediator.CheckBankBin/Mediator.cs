using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.CheckBankBin
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cardNumber = string.Empty;
                var property = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString()).Properties().SingleOrDefault(x => x.Name == "SourcePAN" || x.Name == "sourcePAN");
                if (property != null)
                    cardNumber = property.Value.ToString();

                if (string.IsNullOrEmpty(cardNumber))
                {
                    dispatcherMessage.SetExtraValue("BankBinStatus", BankBinStatus.CardNumberNotfound);
                    logger.MediatorInFlowData("cardNumber is null");
                }
                else
                {
                    if (cardNumber.StartsWith(SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"]) || cardNumber.StartsWith(SystemSettings.RequestManagerOptions.MediatorOptions["SecondBin"]))
                    {
                        //صادرکنندگی
                        dispatcherMessage.SetExtraValue("BankBinStatus", BankBinStatus.Issuer);
                        logger.MediatorInFlowData("cardNumber for Issuer");
                    }
                    else
                    {
                        //پذیرندگی
                        dispatcherMessage.SetExtraValue("BankBinStatus", BankBinStatus.Acquirer);
                        logger.MediatorInFlowData("cardNumber for Acquirer");
                    }
                }

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
    
    public enum BankBinStatus
    {
        CardNumberNotfound, Issuer, Acquirer
    }
}
