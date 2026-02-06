using Mediator.Ex.Chakad.Deactivation.Models.SubModels;
using Mediator.Ex.Chakad.Deactivation.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.Deactivation.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DeActivationResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {

            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)DeActivationRsCodes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = DeActivationResultData.Set(requestTraceId)
            };
        }
    }
}
