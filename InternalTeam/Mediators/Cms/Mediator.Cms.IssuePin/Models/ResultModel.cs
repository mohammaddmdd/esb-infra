using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Cms.IssuePin.Models
{
    public interface IResponseBody { }

    internal class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message, SuccessResponseModel successResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataModel.Create(successResponseModel)
            }.ToJson();
        }
    }
}
