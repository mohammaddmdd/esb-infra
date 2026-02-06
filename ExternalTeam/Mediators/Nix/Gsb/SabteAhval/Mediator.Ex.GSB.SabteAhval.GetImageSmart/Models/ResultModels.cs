using ResultData = Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels.IResultData;
using Mediator.Ex.GSB.SabteAhval.GetImageSmart.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels;

namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, string image = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = SuccessResultData.Set(image, traceId: traceId)
            };
        }

        public static Result Create(Message message, object exception, string image = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = SuccessResultData.Set(image, exception, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false,
                ResultData = UnsuccessResultData.Set(traceId)
            };
        }
    }
}
