using Mediator.Ex.PodIpg.HandShake.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.HandShake.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                RsCode = message.RsCode,
                ResultData = message.RsCode == (int)RsCodeTypes.SuccessResult ? ResultData.Set(response) : null
            };
        }
    }
}
