using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.CustomerSignatureChange.Models
{
    public interface IResponseBody { }

    public class BaseResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        public static string Create(Message message)
        {
            return new BaseResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            }.ToJson();
        }
    }

    public class ResultModel : BaseResultModel
    {
        public string CustomerNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocsId { get; set; }

        public static string Create(Message message, ResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                CustomerNumber = responseModel.CustomerNumber,
                IdentificationDocsId = responseModel.IdentificationDocsId
            }.ToJson();
        }
    }
}