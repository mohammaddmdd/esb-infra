using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UpdateLegalCustomer.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, string customerNumber = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(customerNumber)
            }.ToJson();
        }
    }

    public class Result
    {
        public string CustomerNumber { get; set; }

        public static Result Set(string customerNumber)
        {
            return string.IsNullOrEmpty(customerNumber)
                ? null
                : new Result
                {
                    CustomerNumber = customerNumber
                };
        }
    }
}
