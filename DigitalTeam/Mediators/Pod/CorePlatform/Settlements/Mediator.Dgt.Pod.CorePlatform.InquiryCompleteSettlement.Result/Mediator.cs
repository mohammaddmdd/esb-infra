using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.InquiryResultModels;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using CompleteSettlementResult = Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.Result;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result
{
    /// <summary>
    /// ESBDGT-373, ESBDGT-424
    /// تسویه
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

                var extraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.InquiryCompleteSettlementMediatorName.ToUpper()}")?.ToSafeString();
                var inquiryResult = extraValue.JsonDeserialize<InquiryResult>();

                dispatcherMessage.EndPointResponse = CompleteSettlementResult.Create(inquiryResult).ToSafeJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}