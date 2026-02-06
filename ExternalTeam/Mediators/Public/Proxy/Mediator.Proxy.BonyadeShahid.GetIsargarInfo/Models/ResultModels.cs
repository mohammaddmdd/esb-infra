using ResultData = Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Models.SubModels.ResultData;
using Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Response response)
        {
            if (response is null)
                return null;

            return new Result
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                ResultData = response.ResponseResultData != null ? ResultData.Create(response.ResponseResultData) : null
            };
        }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
            };
        }
    }
}
