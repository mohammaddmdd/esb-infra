using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Cms.IssueOrExtendCreditCard.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, string cardAccountState = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(cardAccountState)
            }.ToJson();
        }
    }
    public class Result
    {
        public string CardAccountState { get; set; }
        public static Result Set(string cardAccountState)
        {
            return string.IsNullOrEmpty(cardAccountState) ? null : new Result
            {
                CardAccountState = cardAccountState
            };
        }
    }
}
