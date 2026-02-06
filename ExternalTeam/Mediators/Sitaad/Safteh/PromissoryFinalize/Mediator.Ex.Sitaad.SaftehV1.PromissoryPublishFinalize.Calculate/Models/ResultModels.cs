using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Shared;
using ResultData = Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Models.SubModels.ResultData;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new Result
            {
                IsSuccess = inputRequest.RsCode == (int)RsCodeType.SuccessResult,
                Message = inputRequest.Message,
                RsCode = inputRequest.RsCode,
                ResultData = ResultData.Create(inputRequest)
            };
        }
    }
}
