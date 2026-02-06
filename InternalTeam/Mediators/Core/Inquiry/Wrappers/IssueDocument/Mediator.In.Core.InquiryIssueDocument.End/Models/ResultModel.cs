using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.InquiryIssueDocument.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(Message message, 
            InquiryDepositServicesResponseModel issueDocumentResponseModel,
            PodIssueDocumentResponseModel podIssueDocumentResponse,
            BatchPodPayaResponseModel batchPodPayaResponseModel,
            CompleteSettlementResponseModel completeSettlementList,
            BtmAsyncRequestReportResponse btmAsyncRequestReportResponse,
            bool isBatchIssueDoc = false)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Set(issueDocumentResponseModel, podIssueDocumentResponse, batchPodPayaResponseModel, completeSettlementList, btmAsyncRequestReportResponse, isBatchIssueDoc)
            }.ToJson();
        }
    }
}
