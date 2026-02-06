using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultData = Mediator.Shaparak.Hub.CustomerAgentInquiry.Models.SubModels.ResultData;

namespace Mediator.Shaparak.Hub.CustomerAgentInquiry.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        public static Result Set(Message message, Response response, List<ErrorItemWithValue> errors = null)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = ResultData.Set(response)
            };
        }
    }
}
