using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;
using Mediator.Ex.Pod.PodTransfer.Models.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Message = ServiceBus.ApiGateway.Core.Business.Models.Message;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response, bool isSuccess)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = isSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
