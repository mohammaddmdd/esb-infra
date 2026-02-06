using Mediator.In.Core.InquirySatna.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.InquirySatna.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                if (string.IsNullOrEmpty(inputRequestModel.TransactionId))
                {
                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Core.SearchSatnaDetails");
                    index.IsActive = false;
                }
                else
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", inputRequestModel.ToJson());


                if (string.IsNullOrEmpty(inputRequestModel.PodTransactionId))
                {
                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement");
                    index.IsActive = false;
                }
               else
                {
                    dispatcherMessage.SetExtraValue("RequestTransactionId", inputRequestModel.PodTransactionId);
                    dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.INQUIRYCOMPLETESETTLEMENT", inputRequestModel.ToJson());
                    dispatcherMessage.SetExtraValue("CommingFromInquiry", true);
                }

                if (string.IsNullOrEmpty(inputRequestModel.AsyncTrackerId))
                {
                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Core.SearchGroupSatnaDetails");
                    index.IsActive = false;
                }
               
                if (inputRequestModel.PodTransactionIdList == null || !inputRequestModel.PodTransactionIdList.AnyNotNull())
                {
                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Core.InquiryBatchPod");
                    index.IsActive = false;
                    index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Core.BatchInquiryCompleteSettlement");
                    index.IsActive = false;
                }
                else
                {
                    dispatcherMessage.SetExtraValue("CommingFromAsyncRequestReport", true);
                    
                        dispatcherMessage.SetExtraValue("TransactionIds", inputRequestModel.PodTransactionIdList);
                }

                if (dispatcherMessage.ApiOptions["ESB-IN-InquiryFromPodService"] == "true")
                {
                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Core.InquiryBatchPod");
                    index.IsActive = false;

                }
                else
                {
                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Core.BatchInquiryCompleteSettlement");
                    index.IsActive = false;
                }

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue("CommingFromInquiry", true);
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
