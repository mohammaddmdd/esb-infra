using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.ChallengeCode.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        internal static Result CreateSuccess(Message message, Response response, string requestTraceId)
        {
            if (message == null || response == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SubModels.SuccessResultData.Create(response, requestTraceId),
            };
        }

        internal static Result CreateUnsuccess(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {
            if (message == null) return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ErrorList = errors != null && errors.Any() ? errors : null,
                ResultData = SubModels.ResultData.Create(requestTraceId)
            };
        }
    }
}
