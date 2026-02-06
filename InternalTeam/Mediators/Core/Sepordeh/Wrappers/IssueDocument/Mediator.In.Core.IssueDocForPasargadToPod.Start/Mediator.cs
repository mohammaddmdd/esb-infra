using Mediator.In.Core.IssueDocForPasargadToPod.Start.Helper;
using Mediator.In.Core.IssueDocForPasargadToPod.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.ComponentModel;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var mainInput = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (mainInput.TransferType.ToUpper() == TransferType.ISSUEPASARGADTOPOD.ToString())
                {
                    logger.LogInformation($"TransferTypeIs: {mainInput.TransferType},MediateToNextStep.");
                    //dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument").IsActive = false;
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.FlowState = true;
                    return;
                }

                var type = CommonHelper.GetTransferType(dispatcherMessage, mainInput.TransferType);
                var incomignIssueReq = IssueDocumentRequestModel.Create(mainInput, type);
                var incomingTransferPodReq = PodTransferRequestModel.Create(mainInput,type);

                dispatcherMessage.SetExtraValue("IssueModel", incomignIssueReq.ToSafeJson());
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.POD.PODTRANSFER", incomingTransferPodReq.ToSafeJson());

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.FlowState = true;


            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }



    }
}
