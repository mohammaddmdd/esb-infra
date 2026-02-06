using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Sinap.InwayGetList.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        public static Result Set(Message message, InwayGetListResult response = null, List<ErrorItemWithValue> errors = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = SubModels.ResultData.Set(response)
            };
        }
    }
}
