using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.SmartTurn.GetCenterService.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.SmartTurn.GetCenterService.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        internal static Result Create(Message message, Response response)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SubModels.ResultData.Set(response)
            };
        }

        internal static Result Create(Message message, List<ErrorItem> errors)
        {
            if (message == null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors,                
            };
        }
    }
}
