using ResultData = Mediator.Ex.Sitaad.Refahi.GetToken.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Refahi.GetToken.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Refahi.GetToken.Shared;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.GetToken.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItems> ErrorList { get; set; }

        public static Result Create(Message message, RedisData redisData)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.SetFromRedis(redisData)
            };
        }

        public static Result Create(Message message, Data response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = response != null ? ResultData.SetFromResponse(response) : null
            };
        }
    }
}
