using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                if (inputRequest.OmurMaliatiInputData == null || !inputRequest.OmurMaliatiInputData.Any())
                {
                    var result = Result.Create(await requestManager.GetResultMessageByRsCode(1038));
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.FlowState = false;
                    return;
                }
                var outputRequest = inputRequest.OmurMaliatiInputData.Select(OutputRequest.Set).ToList();
                dispatcherMessage.SetExtraValue("TaxPayerClaim", inputRequest.TaxRequestClaim.ToSafeJson());
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SITAAD.TAXPAYER.BANKTRANSACTIONS", outputRequest.ToSafeJson());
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