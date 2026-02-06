using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Safteh.SettlementRequest.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using EsbResultData = Mediator.Ex.Safteh.SettlementRequest.Models.SubModels.ResultData;

namespace Mediator.Ex.Safteh.SettlementRequest.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }
        public static Result Create(Message message, Response response)
        {
            if (message == null || response == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == (int)RsCodeType.SuccessResult ? EsbResultData.Create(response) : null
            };
        }
    }
}
