using Mediator.In.Core.InquiryIssueDocument.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.InquiryIssueDocument.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var issueDocJsonResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.INQUIRYDEPOSITSERVICES");
                var podResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.INQUIRYCOMPLETESETTLEMENT");
                var batchPodInquiryResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.InquiryBatchPod".ToUpper());
                var batchCompleteSettlementInquiryResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.BatchInquiryCompleteSettlement".ToUpper());
                 
                dispatcherMessage.EndPointResponse = await GenerateResponse(issueDocJsonResponse, podResultJson, batchPodInquiryResultJson, batchCompleteSettlementInquiryResultJson, requestManager,dispatcherMessage);
                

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

        private async Task<string> GenerateResponse(string issueDocJsonResponse,string podResultJson,string batchPodInquiryResultJson,
            string batchCompleteSettlementInquiryResultJson, IRequestManager requestManager, IDispatcherMessage dispatcherMessage)
        {

            InquiryDepositServicesResponseModel issueDocumentResultModel = null;
            PodIssueDocumentResponseModel podIssueDocumentResponseModel = null;
            BatchPodPayaResponseModel batchPodIssueDocumentResponseModel = null;
            CompleteSettlementResponseModel batchCompleteSettlementInquiryResultModel = null;
            bool isBatchIssueDoc=false;
            if (!string.IsNullOrEmpty(issueDocJsonResponse))
            {
                isBatchIssueDoc = dispatcherMessage.GetExtraValue<bool>("IsBatchIssueDoc");
               issueDocumentResultModel = issueDocJsonResponse.JsonDeserialize<InquiryDepositServicesResponseModel>();
            }
               

            if (!string.IsNullOrEmpty(podResultJson))
                podIssueDocumentResponseModel = podResultJson.JsonDeserialize<PodIssueDocumentResponseModel>();

            if (!string.IsNullOrEmpty(batchPodInquiryResultJson))
                batchPodIssueDocumentResponseModel = batchPodInquiryResultJson.JsonDeserialize<BatchPodPayaResponseModel>();

            if (!string.IsNullOrEmpty(batchCompleteSettlementInquiryResultJson))
                batchCompleteSettlementInquiryResultModel = batchCompleteSettlementInquiryResultJson.JsonDeserialize<CompleteSettlementResponseModel>();

            var message = new Message();
            
                message = await requestManager.GetResultMessageByRsCode(1);

            var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
            var BTMAsyncRequestReportResponse = inputRequestModel.MetaData?.JsonDeserialize<BtmAsyncRequestReportResponse>();
            var result = ResultModel.Set(message, issueDocumentResultModel, podIssueDocumentResponseModel, batchPodIssueDocumentResponseModel, batchCompleteSettlementInquiryResultModel, BTMAsyncRequestReportResponse, isBatchIssueDoc);
            return result;
        }

    }
}
