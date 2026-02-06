using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.Pichak.IssuerInquiry
{
    public class FailedResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
    public class PichackFailedResponseModel : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        internal string CreateResponse(Message message, string traceId)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
                ErrorList = (object)null,
                ResultData = new
                {
                    RequestTraceId = traceId
                }
            }.ToJson();
        }
    }
    public class PichackFailedValidationResponseModel : FailedResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }

        internal async Task<string> CreateResponseAsync(IRequestManager requestManager, Message message, string traceId)
        {
            var validationMessage = await requestManager.GetResultMessageByRsCode(1038);
            var errorList = ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new
                {
                    Desc = validationMessage.FaMessage,
                    Code = validationMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                });
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
                ErrorList = errorList != null && errorList.Any() ? errorList : null,
                ResultData = new
                {
                    RequestTraceId = traceId
                }
            }.ToJson();
        }
    }
}
