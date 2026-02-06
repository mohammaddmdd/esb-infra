using Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels;
using Mediator.Ex.IranianRanking.GetBasicReport.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetBasicReport.Models
{
    public interface IResult { }
    public class Result: IResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, List<ErrorItem> errors = null)
        {
            if (message == null) return null;
            return new Result
            {
                ErrorList = errors,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            };
        }

        public static Result Create(Message message)
        {
            if (message == null) return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            };
        }

    }

    public class ResultRealPerson : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataRealPerson ResultData { get; set; }

        public static ResultRealPerson Create(Message message, Response response)
        {
            if (message == null) return null;
            return new ResultRealPerson
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataRealPerson.Create(response)
            };
        }
    }

    public class ResultLegalPerson : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataLegalPerson ResultData { get; set; }

        public static ResultLegalPerson Create(Message message, Response response = null, List<ErrorItem> errors = null)
        {
            if (message == null) return null;
            return new ResultLegalPerson
            {
                ErrorList = errors,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataLegalPerson.Create(response)
            };
        }
    }
}
