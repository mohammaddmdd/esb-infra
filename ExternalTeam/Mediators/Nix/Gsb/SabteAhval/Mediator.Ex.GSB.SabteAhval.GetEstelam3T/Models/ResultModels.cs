using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels;
using ResultData = Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels.IResultData;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, object exception = null, Return response = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = SuccessResultData.Set(response, exception, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false,
                ResultData = UnsuccessResultData.Set(traceId)
            };
        }
    }
}
