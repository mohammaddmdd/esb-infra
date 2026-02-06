using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels.ResultData;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models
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

        public static SuccessResult SetLegal(Message message, Response response)
        {
            if (message is null || response is null) return null;

            return new SuccessResult
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.SetLegal(response)
            };
        }

        public static SuccessResult SetReal(Message message, Response response)
        {
            if (message is null || response is null) return null;

            return new SuccessResult
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.SetReal(response)
            };
        }

        public static SuccessResult Create(Message message)
        {
            if (message is null) return null;

            return new SuccessResult
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
}
