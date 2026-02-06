using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Shared;

namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(Response response)
        {
            if (response is null)
                return null;

            return new Result
            {
                IsSuccess = response.RsCode == (int)RsCodeType.SuccessResult,
                Message = response.Message,
                RsCode = response.RsCode,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
