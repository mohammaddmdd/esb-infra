using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Bi.ViewDepositTransaction.Models
{
    public class ResultModelV2: IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataModelV2> ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, ResponseModel responseModel = null)
        {
            return new ResultModelV2
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModelV2.Create(responseModel)
            }.ToJson();
        }
    }
}
