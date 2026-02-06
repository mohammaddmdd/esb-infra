using Mediator.Ex.Pod.GetEventsBasic.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.GetEventsBasic.Models.ResultModels
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message, Response response, ILogger logger)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Create(response, logger)
            };
        }
    }
}
