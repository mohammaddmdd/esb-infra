using Mediator.Ex.Newspaper.GetNews.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Ex.Newspaper.GetNews.Models.SubModels.ResultData;

namespace Mediator.Ex.Newspaper.GetNews.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, List<NewsResponse> response)
        {
            if (message == null) return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
