using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.Cartable.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Ex.Chakad.Cartable.Models.SubModels.ResultData;

namespace Mediator.Ex.Chakad.Cartable.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result CreateSuccess(Message message, List<Response> response, string requestTraceId)
        {
            if (message is null || response is null || !response.Any())
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Create(response, requestTraceId),
            };
        }

        public static Result CreateUnSuccess(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {
            if (message == null) return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ErrorList = errors != null && errors.Any() ? errors : null,
                ResultData = ResultData.Create(requestTraceId)
            };
        }
    }
}
