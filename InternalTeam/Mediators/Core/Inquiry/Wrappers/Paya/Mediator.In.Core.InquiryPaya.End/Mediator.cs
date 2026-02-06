using Mediator.In.Core.InquiryPaya.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.InquiryPaya.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var batchPayaResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.SearchGroupPayaDetails".ToUpper());
                var batchPodInquiryResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.InquiryBatchPod".ToUpper());
                var payaResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.SEARCHPAYADETAILS");
                var podResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.INQUIRYCOMPLETESETTLEMENT");
                var batchCompleteSettlementInquiryResultJson = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.BatchInquiryCompleteSettlement".ToUpper());
                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                    {
                        "IsFromNewPaya",
                        new string[] {
                dispatcherMessage.GetExtraValue<bool>("FromNewPaya").ToSafeString()
                }
                    }
                };

                dispatcherMessage.EndPointResponse = await GenerateResponse(payaResultJson, podResultJson, batchPayaResultJson, batchPodInquiryResultJson, batchCompleteSettlementInquiryResultJson, requestManager, dispatcherMessage);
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

        private async Task<string> GenerateResponse(string payaResultJson, string podResultJson,
          string batchPayaResultJson, string batchPodInquiryResultJson, string batchCompleteSettlementInquiryResultJson, IRequestManager requestManager,IDispatcherMessage dispatcherMessage)
        {

            PodPayaResponseModel podResultModel = null;
            PayaResponseModel payaResponseModel = null;
            BatchPayaResponseModel batchPayaResponseModel = null;
            BatchPodPayaResponseModel batchPodPayaResponseModel = null;
            CompleteSettlementResponseModel batchCompleteSettlementInquiryResultModel = null;

            if (!string.IsNullOrEmpty(payaResultJson))
                payaResponseModel = payaResultJson.JsonDeserialize<PayaResponseModel>();

            if (!string.IsNullOrEmpty(podResultJson))
                podResultModel = podResultJson.JsonDeserialize<PodPayaResponseModel>();

            if (!string.IsNullOrEmpty(batchPayaResultJson))
                batchPayaResponseModel = batchPayaResultJson.JsonDeserialize<BatchPayaResponseModel>();


            if (!string.IsNullOrEmpty(batchPodInquiryResultJson))
                batchPodPayaResponseModel = batchPodInquiryResultJson.JsonDeserialize<BatchPodPayaResponseModel>();

            if (!string.IsNullOrEmpty(batchCompleteSettlementInquiryResultJson))
                batchCompleteSettlementInquiryResultModel = batchCompleteSettlementInquiryResultJson.JsonDeserialize<CompleteSettlementResponseModel>();

            var message = new ServiceBus.ApiGateway.Core.Business.Models.Message();
            if (batchPodPayaResponseModel != null && !batchPodPayaResponseModel.IsSuccess)
            {
                message.FaMessage = batchPodPayaResponseModel.Message;
                message.RsCode = batchPodPayaResponseModel.RsCode;
            }
            else
                message = await requestManager.GetResultMessageByRsCode(1);
            var transactionKind = payaResponseModel != null || podResultModel != null ? "Paya" : "BatchPaya";

            var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
            var BTMAsyncRequestReportResponse = inputRequestModel.MetaData?.JsonDeserialize<BtmAsyncRequestReportResponse>();

            var result = ResultModel.Set(message, transactionKind, payaResponseModel, podResultModel, batchPayaResponseModel,
                batchPodPayaResponseModel, batchCompleteSettlementInquiryResultModel, BTMAsyncRequestReportResponse);
            return result;
        }
    }
}
