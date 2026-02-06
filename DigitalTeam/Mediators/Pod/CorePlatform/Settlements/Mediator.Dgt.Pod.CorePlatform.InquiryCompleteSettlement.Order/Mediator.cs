using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Order.Models;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Order
{
    /// <summary>
    /// ESBDGT-373, ESBDGT-424, ESBDGT-474 ,ESBDGT-879
    /// تسویه
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest,
                    dispatcherMessage.ApiOptions[Settings.Size].ToSafeInt(),
                    dispatcherMessage.ApiOptions[Settings.Offset].ToSafeInt());

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.InquiryCompleteSettlementMediatorName.ToUpper()}", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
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