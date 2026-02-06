using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.EnableMandate.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(responseModel),
            }.ToJson();
        }
    }

    public class Result
    {
        public string MandateRequestId { get; set; }
        public string LatestDescription { get; set; }
        public string State { get; set; }

        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                MandateRequestId = responseModel.MandateRequestId,
                LatestDescription = responseModel.LatestDescription,
                State = responseModel.State
            };
        }
    }
}
