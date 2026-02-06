using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.ModernBanking.GetLoginOtp.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, string otp = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess ? Result.Set(otp) : null
            }.ToJson();
        }
    }

    public class Result
    {
        public string Otp { get; set; }

        public static Result Set(string otp)
        {
            return new Result { Otp = string.IsNullOrEmpty(otp) ? "" : otp };
        }
    }
}
