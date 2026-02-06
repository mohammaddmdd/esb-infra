using Mediator.Dgt.PodDgt.GetShebaInfo.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetShebaInfo.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)ResultCodeTypes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response)
            };
        }       
    }
}
