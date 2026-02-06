using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.ValidationArmedForcesPlans.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public bool? ValidationResult { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }

        public static List<Result> Set(ResponseModel responseModel)
        {
            return responseModel?.Report?.Select(x => new Result
            {
                ValidationResult = x.RESULT,
                ErrorCode = x.ERROR_CODE,
                ErrorMessage = x.ERROR_DESC
            }).ToList();
        }
    }
}
