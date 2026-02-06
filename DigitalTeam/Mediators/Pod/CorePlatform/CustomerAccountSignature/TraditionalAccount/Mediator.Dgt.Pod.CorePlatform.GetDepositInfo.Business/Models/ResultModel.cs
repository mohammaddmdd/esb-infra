using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Business.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result CreateSuccess(Response response, ILogger logger)
        {
            if (response == null)
                return null;

            return new Result()
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = ResultData.Create(response?.ResultData)
            };
        }

        public static Result CreateUnSuccess(Response response)
        {
            if (response == null)
                return null;

            return new Result()
            {
                IsSuccess = false,
                RsCode = response.RsCode,
                Message = response.Message
            };
        }
    }
}
