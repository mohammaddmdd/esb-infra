using Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Models;
using Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Shareds;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }

    public class ResultWithData : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static ResultWithData Create(Response result)
        {
            if (result is null)
                return null;
            return new ResultWithData
            {
                IsSuccess = result.RsCode == (int)RsCodeType.SuccessResult,
                Message = result.Message,
                RsCode = result.RsCode
            };
        }
    }
}
