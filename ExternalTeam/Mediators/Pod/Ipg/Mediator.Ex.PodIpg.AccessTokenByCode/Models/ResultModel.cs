using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.AccessTokenByCode.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response, ResponseTokenData tokenData)
        {
            if (message == null)
                return null;

            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response, tokenData)
            };
        }
    }
}
