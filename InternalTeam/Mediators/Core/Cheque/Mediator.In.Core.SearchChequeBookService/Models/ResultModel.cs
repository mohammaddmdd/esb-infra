using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.SearchChequeBookService.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        internal static string Create(Message message, ResponseModel response = null)
        {
            return new ResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = response == null ? null : ResultDataModel.Set(response.ChequeBookSearchReturnVO)
            }.ToJson();
        }
    }
}