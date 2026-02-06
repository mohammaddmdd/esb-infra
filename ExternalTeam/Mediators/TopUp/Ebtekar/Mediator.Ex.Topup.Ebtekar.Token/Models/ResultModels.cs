using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Topup.Ebtekar.Token.Shareds;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Topup.Ebtekar.Token.Models.SubModels;
using ResultData = Mediator.Ex.Topup.Ebtekar.Token.Models.SubModels.ResultData;

namespace Mediator.Ex.Topup.Ebtekar.Token.Models
{
    public interface IResponseBody { }

    public class Result : IResponseBody
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response = null)
        {
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response)
            };
        }

        public static Result Create(Message message, CacheRedis response)
        {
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
