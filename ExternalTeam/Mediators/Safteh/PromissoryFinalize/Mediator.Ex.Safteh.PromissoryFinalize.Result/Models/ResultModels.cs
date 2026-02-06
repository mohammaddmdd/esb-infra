using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Safteh.PromissoryFinalize.Result.Shared;
using Mediator.Ex.Safteh.PromissoryFinalize.Result.Models.SubModels;
using ResultData = Mediator.Ex.Safteh.PromissoryFinalize.Result.Models.SubModels.ResultData;

namespace Mediator.Ex.Safteh.PromissoryFinalize.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(SaftehInputRequest saftehInputRequest, SatnaInputRequest satnaInputRequest = null)
        {
            if (saftehInputRequest is null)
                return null;

            return new Result
            {
                RsCode = saftehInputRequest.RsCode,
                Message = saftehInputRequest.Message,
                IsSuccess = saftehInputRequest.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Set(saftehInputRequest, satnaInputRequest)
            };
        }
    }
}
