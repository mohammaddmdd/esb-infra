using Newtonsoft.Json;
using ResultData = Mediator.Ex.Sitaad.Gomrok.WS96.Models.Submodels.ResultData;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Gomrok.WS96.Shared;

namespace Mediator.Ex.Sitaad.Gomrok.WS96.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Response response = null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response),
            };
        }
    }
}
