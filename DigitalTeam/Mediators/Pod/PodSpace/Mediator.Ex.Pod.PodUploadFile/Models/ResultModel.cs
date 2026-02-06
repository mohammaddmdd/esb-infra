using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodUploadFile.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result CreateSuccess(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataSuccess.Set(response)
            };
        }

        public static Result CreateFailed(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.RsCode == 0 && !string.IsNullOrEmpty(response?.Message) ? response.Message : message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataFailed.Set(response)
            };
        }
    }
}
