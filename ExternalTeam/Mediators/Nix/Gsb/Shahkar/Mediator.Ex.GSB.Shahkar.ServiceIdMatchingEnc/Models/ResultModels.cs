using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Models.SubModels;
using ResultData = Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Models.SubModels.ResultData;

namespace Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItems> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, ResponseData data, string requestId, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = ResultData.CreateSuccess(data, requestId, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, string requestId, long? response, string traceId = null)
        {
            if (message is null || string.IsNullOrWhiteSpace(requestId) || response is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false,
                ResultData = ResultData.CreateUnSuccess(message, requestId, response, traceId)
            };
        }
    }
}
