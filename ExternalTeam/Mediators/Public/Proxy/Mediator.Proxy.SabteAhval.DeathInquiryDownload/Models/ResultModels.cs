using Mediator.Proxy.SabteAhval.DeathInquiryDownload.Models.SubModels;
using Mediator.Proxy.SabteAhval.DeathInquiryDownload.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Proxy.SabteAhval.DeathInquiryDownload.Models
{
    public class ResultBase
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty("Issucces")]
        public bool IsSuccess { get; set; }

        public static ResultBase Set(Message message)
        {
            if (message == null)
                return null;

            return new ResultBase
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }

    public class FailedResult : ResultBase
    {
        public FailedResultData ResultData { get; set; }

        public static FailedResult Set(Response response)
        {
            if (response == null)
                return null;

            return new FailedResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                ResultData = null
            };
        }
    }

    public class SuccessResult : ResultBase
    {
        public SuccessResultData ResultData { get; set; }

        public static SuccessResult Set(Response response)
        {
            if (response == null)
                return null;

            return new SuccessResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                ResultData = SuccessResultData.Create(response.ResultData)
            };
        }
    }    
}
