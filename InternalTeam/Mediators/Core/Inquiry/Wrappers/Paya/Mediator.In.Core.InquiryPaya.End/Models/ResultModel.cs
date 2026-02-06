using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.InquiryPaya.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(Message message, string transactionKind, PayaResponseModel payaResultModel = null, PodPayaResponseModel podResultModel = null,
            BatchPayaResponseModel batchPayaResponseModel = null, BatchPodPayaResponseModel batchPodPayaResponseModel = null,
            CompleteSettlementResponseModel completeSettlementList = null, BtmAsyncRequestReportResponse btmAsyncRequestReportResponse = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Set(transactionKind, payaResultModel, podResultModel, batchPayaResponseModel, batchPodPayaResponseModel, completeSettlementList, btmAsyncRequestReportResponse)
            }.ToJson();
        }
    }
}
