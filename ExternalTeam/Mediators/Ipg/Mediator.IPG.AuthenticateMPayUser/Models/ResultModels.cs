using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.IPG.AuthenticateMPayUser.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IPG.AuthenticateMPayUser.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static Result Create(Message message, AuthenticateMPayUserResult resposne )
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SubModels.ResultData.Set(resposne)
            };
        }
    }
}
