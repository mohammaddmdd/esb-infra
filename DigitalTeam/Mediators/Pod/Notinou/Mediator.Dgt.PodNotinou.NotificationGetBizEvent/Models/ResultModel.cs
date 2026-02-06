using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(Message message, Response response, ILogger logger)
        {
            if (message == null)
                return null;

            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response, logger)
            };

        }
    }
}
