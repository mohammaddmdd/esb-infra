using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Order.Models;
using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Order
{
    /// <summary>
    /// ESBDGT-819, ESBDGT-820 , ESBDGT-821 ,ESBDGT-879 ,,ESBDGT-919, ESBDGT-959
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



                if (dispatcherMessage.StaticValues.TryGetValue(Settings.ToolCode, out var toolCode) && !string.IsNullOrWhiteSpace(toolCode))
                    dispatcherMessage.SetExtraValue(ConstVariables.ToolCode, dispatcherMessage.StaticValues[Settings.ToolCode].ToSafeString());

                else
                    dispatcherMessage.SetExtraValue(ConstVariables.ToolCode, inputRequest.ToolCode.ToSafeString());



                if (string.IsNullOrWhiteSpace(inputRequest.Token) && string.IsNullOrWhiteSpace(inputRequest.BranchCode))
                {
                    if (!string.IsNullOrWhiteSpace(inputRequest.PodToken))
                    {
                        logger.LogInformation($"CompleteSettlement Is not Branch and will go to Mediator:{ConstVariables.SettlementWithoutConfirm} to start");
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.SettlementWithoutConfirm);
                    }
                    else
                    {
                        logger.LogInformation($"CompleteSettlement Is not Branch and will go to Meditor:{ConstVariables.InquiryPodAccountOrder} to start");
                        dispatcherMessage.SetExtraValue($"{ConstVariables.IsBranch}", false);
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.InquiryPodAccountOrder);
                    }
                }
                else
                {
                    logger.LogInformation("CompleteSettlement Is Branch");
                    dispatcherMessage.SetExtraValue($"{ConstVariables.IsBranch}", true);
                    dispatcherMessage.IsPreMediationStep = true;
                }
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