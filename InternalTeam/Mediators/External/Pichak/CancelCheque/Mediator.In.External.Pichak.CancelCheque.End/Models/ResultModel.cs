
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.External.Pichak.CancelCheque.End.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string RequestTraceId { get; set; }
        public static string Set(PureResultModel pureResultModel)
        {
            return new ResultModel
            {
                IsSuccess = pureResultModel.IsSuccess,
                Message = pureResultModel.Message,
                RsCode = pureResultModel.RsCode,
                RequestTraceId = pureResultModel.ResultData?.RequestTraceId
            }.ToJson();
        }
    }
}
