using Mediator.In.Core.InquirySatna.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.InquirySatna.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var batchSatnaResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.SearchGroupSatnaDetails".ToUpper());
                var batchPodInquiryResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.InquiryBatchPod".ToUpper());
                var satnaResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.SEARCHSATNADETAILS");
                var podResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.INQUIRYCOMPLETESETTLEMENT");
                var batchCompleteSettlementInquiryResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.BatchInquiryCompleteSettlement".ToUpper());
               
                dispatcherMessage.EndPointResponse = await GenerateResponse(satnaResultJson, podResultJson, batchSatnaResultJson, batchPodInquiryResultJson, batchCompleteSettlementInquiryResultJson, requestManager,dispatcherMessage);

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

        private async Task<string> GenerateResponse( string satnaResultJson,string podResultJson,
            string batchSatnaResultJson,string batchPodInquiryResultJson,string batchCompleteSettlementInquiryResultJson, IRequestManager requestManager,IDispatcherMessage dispatcherMessage)
        {

            PodSatnaResponseModel podResultModel = null;
            SatnaResponseModel satnaResponseModel = null;
            BatchSatnaResponseModel batchSatnaResponseModel = null;
            BatchPodSatnaResponseModel batchPodSatnaResponseModel = null;
            CompleteSettlementResponseModel batchCompleteSettlementInquiryResultModel = null;

            if (!string.IsNullOrEmpty(satnaResultJson))
                satnaResponseModel = satnaResultJson.JsonDeserialize<SatnaResponseModel>();

            if (!string.IsNullOrEmpty(podResultJson))
                podResultModel = podResultJson.JsonDeserialize<PodSatnaResponseModel>();

            if (!string.IsNullOrEmpty(batchSatnaResultJson))
                batchSatnaResponseModel = batchSatnaResultJson.JsonDeserialize<BatchSatnaResponseModel>();
               

            if (!string.IsNullOrEmpty(batchPodInquiryResultJson))
                batchPodSatnaResponseModel = batchPodInquiryResultJson.JsonDeserialize<BatchPodSatnaResponseModel>();

            if (!string.IsNullOrEmpty(batchCompleteSettlementInquiryResultJson))
                batchCompleteSettlementInquiryResultModel = batchCompleteSettlementInquiryResultJson.JsonDeserialize<CompleteSettlementResponseModel>();

            var message = new ServiceBus.ApiGateway.Core.Business.Models.Message();
            if (batchPodSatnaResponseModel != null && !batchPodSatnaResponseModel.IsSuccess)
            {
                message.FaMessage = batchPodSatnaResponseModel.Message;
                message.RsCode = batchPodSatnaResponseModel.RsCode;
            }
            else
                message = await requestManager.GetResultMessageByRsCode(1);
            var transactionKind = satnaResponseModel != null || podResultModel != null ? "Satna" : "BatchSatna";

            var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
            var BTMAsyncRequestReportResponse = inputRequestModel.MetaData?.JsonDeserialize<BtmAsyncRequestReportResponse>();

            var result = ResultModel.Set(message, transactionKind, satnaResponseModel, podResultModel, batchSatnaResponseModel, batchPodSatnaResponseModel, batchCompleteSettlementInquiryResultModel, BTMAsyncRequestReportResponse);
            return result;
        }


    }
}
