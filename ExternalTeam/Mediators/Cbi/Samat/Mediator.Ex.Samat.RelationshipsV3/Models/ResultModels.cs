using Newtonsoft.Json;
using Mediator.Ex.Samat.RelationshipsV3.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Samat.RelationshipsV3.Models.SubModels.ResultData;

namespace Mediator.Ex.Samat.RelationshipsV3.Models
{
    public interface IResponseBody {}
    public class Result :IResponseBody
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response response, List<ErrorItem> errors = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = ResultData.Set(response?.Result),
            };
        }
    }
}
