using ResultData = Mediator.Ex.Newspaper.GetNews.Calculate.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using Mediator.Ex.Newspaper.GetNews.Calculate.Shareds;

namespace Mediator.Ex.Newspaper.GetNews.Calculate.Models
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
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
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
            var isSuccess = result.RsCode == (int)RsCodeType.SuccessResult || result.RsCode == (int)RsCodeType.RecordNotFoundGeneral;
            return new ResultWithData
            {
                IsSuccess = isSuccess,
                Message = result.Message,
                RsCode = result.RsCode,
                ResultData = !isSuccess || (result.RsCode == (int)RsCodeType.SuccessResult && result is null) ? null : ResultData.Create(result.ResultData)
            };
        }
    }
}
