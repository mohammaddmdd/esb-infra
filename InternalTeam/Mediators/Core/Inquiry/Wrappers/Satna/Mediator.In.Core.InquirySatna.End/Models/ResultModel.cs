
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.InquirySatna.End.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }


        public static string Set(Message message,
            string transactionKind,
            SatnaResponseModel satnaResultModel = null, 
            PodSatnaResponseModel podResultModel = null,
            BatchSatnaResponseModel batchSatnaResponseModel = null,
            BatchPodSatnaResponseModel batchPodSatnaResponseModel = null,
            CompleteSettlementResponseModel completeSettlementResponseModel = null,
            BtmAsyncRequestReportResponse btmAsyncRequestReportResponse = null
            )
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode ==1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Set(transactionKind, satnaResultModel, podResultModel,batchSatnaResponseModel,batchPodSatnaResponseModel, completeSettlementResponseModel, btmAsyncRequestReportResponse)
            }.ToJson();
        }
    }
     
}
