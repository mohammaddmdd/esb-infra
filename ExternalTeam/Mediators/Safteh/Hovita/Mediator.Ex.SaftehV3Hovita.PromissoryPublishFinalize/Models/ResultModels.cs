using ResultData = Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models.SubModels.ResultData;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Response response=null)
        {
            if(message is null) return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
