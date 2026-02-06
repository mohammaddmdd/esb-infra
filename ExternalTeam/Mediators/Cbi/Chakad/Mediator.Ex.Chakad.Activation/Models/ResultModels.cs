using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Chakad.Activation.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.Activation.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(Message message, string requestTraceId = null, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = SubModels.ResultData.Create(requestTraceId)
            };
        }
    }
}
