using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.IranianRanking.AccountLogin.Shareds;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.IranianRanking.AccountLogin.Models.SubModels;
using ResultData = Mediator.Ex.IranianRanking.AccountLogin.Models.SubModels.ResultData;

namespace Mediator.Ex.IranianRanking.AccountLogin.Models
{
    public interface IResponseBody { }

    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response)
        {
            if(response is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response.Data)
            };
        }

        public static Result Create(Message message, List<ErrorItem> errors)
        {
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }

        public static Result Create(Message message, CacheRedis response)
        {
            if (response is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response)
            };
        }
    }
}
