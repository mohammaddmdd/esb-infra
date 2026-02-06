using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Pichak.ChequeRefund.Models.SubModels;
using System.Linq;

namespace Mediator.Pichak.ChequeRefund.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static Result Create(Message message, string traceId)
        {
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SubModels.ResultData.Create(traceId)
            };
        }

        public static Result CreateFailedResponse(PichackFailedValidationResponseModel failedResponse, Message validationMessage, Message message, string traceId)
        {
            var errorList = failedResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = validationMessage.FaMessage,
                    Code = validationMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errorList != null && errorList.Any() ? errorList : null,
                ResultData = SubModels.ResultData.Create(traceId)
            };
        }
    }
}
