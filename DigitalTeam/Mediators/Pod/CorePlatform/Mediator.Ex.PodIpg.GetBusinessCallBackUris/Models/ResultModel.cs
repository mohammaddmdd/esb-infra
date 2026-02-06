using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultData = Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResultData;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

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
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
