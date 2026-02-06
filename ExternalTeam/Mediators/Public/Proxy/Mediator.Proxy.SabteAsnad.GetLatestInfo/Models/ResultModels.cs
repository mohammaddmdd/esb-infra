using Mediator.Proxy.SabteAsnad.GetLatestInfo.Models.SubModels;
using Mediator.Proxy.SabteAsnad.GetLatestInfo.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models
{
    public interface IResult { }
    public class Result :IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set()
        {
            return new Result
            {
                IsSuccess = false,
                Message = "ورودی درخواست نمی تواند خالی باشد",
                RsCode = (int)RsCodeType.UnknownError,
                ErrorList = null
            };
        }
    }

    public class SabteAsnadResult : IResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SabteAsnadResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static SabteAsnadResult CreateSuccess(Message message, NixResponse nixResponse = null) 
        {
            if (message is null)
                return null;
            return new SabteAsnadResult
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = nixResponse?.ResultData != null ? SabteAsnadResultData.Set(nixResponse?.ResultData) : null
            };
        }

        public static SabteAsnadResult CreateUnSuccess(Message message)
        {
            if (message is null)
                return null;
            return new SabteAsnadResult
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,                
            };
        }
    }
}
