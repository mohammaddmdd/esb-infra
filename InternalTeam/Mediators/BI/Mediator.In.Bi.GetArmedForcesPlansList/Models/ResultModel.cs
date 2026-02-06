using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.GetArmedForcesPlansList.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }
    }

    public class Result
    {
        public string PlanCode { get; set; }
        public string PlanName { get; set; }
        public static List<Result> Set(ResponseModel responseModel)
        {
            return responseModel?.Report?.Select(x => new Result
            {
                PlanCode = x.PLAN_CODE,
                PlanName = x.PLAN_NAME
            }).ToList();
        }
    }
}
