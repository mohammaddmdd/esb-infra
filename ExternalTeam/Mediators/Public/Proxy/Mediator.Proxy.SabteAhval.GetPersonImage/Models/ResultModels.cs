using ResultData = Mediator.Proxy.SabteAhval.GetPersonImage.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Proxy.SabteAhval.GetPersonImage.Models
{
    public class FailedResult
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public static FailedResult Set(Message message)
        {
            if (message == null)
                return null;

            return new FailedResult
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }

    public class SuccessResult
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static SuccessResult Set(Response response)
        {
            if (response == null)
                return null;

            return new SuccessResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.RsCode == 1,
                ResultData = ResultData.Set(response.ResultData?.Image)
            };
        }
    }
}

