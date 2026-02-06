using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Models
{
    public abstract class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SuccessResult : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static SuccessResult SetLegal(Message message, Response response)
        {
            if (message is null || response is null) return null;

            return new SuccessResult
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SubModels.ResultData.SetLegal(response)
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
                ResultData = SubModels.ResultData.SetReal(response)
            };
        }

        public static SuccessResult Create(Message message)
        {
            if (message is null) return null;
            return new SuccessResult
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            };
        }
    }

    public class UnSuccessResult : Result
    {
        public static UnSuccessResult Set(Message message, List<ErrorItem> errors = null)
        {
            if (message is null) return null;

            return new UnSuccessResult
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors
            };
        }
    }
}
