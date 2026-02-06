using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.IPG.GetStatement.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Set(Message message, GetStatementResult response)
        {
            if (message is null || response is null)
                return null;

            return new Result()
            {
                IsSuccess = response.IsSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(response)
            };
        }
    }
}
