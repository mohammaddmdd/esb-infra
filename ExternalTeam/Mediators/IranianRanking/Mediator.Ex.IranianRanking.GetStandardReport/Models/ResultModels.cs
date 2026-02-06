using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultData = Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels.ResultData;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models
{
    public abstract class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class FailedResult : Result
    {
        public static FailedResult Set(Message message, List<ErrorItem> errors = null)
        {
            if (message is null) return null;

            return new FailedResult
            {
                ErrorList = errors,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            };
        }
    }

    public class SuccessResult : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static SuccessResult Set(Message message, Response response, bool islegal)
        {
            if (message is null) return null;

            return new SuccessResult
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response, islegal)
            };
        }

        public static SuccessResult Set(Message message)
        {
            return new SuccessResult
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData=null
            };
        }
    }

}
