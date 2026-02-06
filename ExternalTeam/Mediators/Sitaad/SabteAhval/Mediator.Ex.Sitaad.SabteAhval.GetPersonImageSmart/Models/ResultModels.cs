using ResultData = Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, string image = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Set(image)
            };
        }
        public static Result Create(Message message, object exception, string image = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = ResultData.Set(image, exception)
            };
        }

    }
}
