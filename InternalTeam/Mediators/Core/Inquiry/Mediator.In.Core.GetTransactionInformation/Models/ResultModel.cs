using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.GetTransactionInformation.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static ResultModel Set(Message message, ResultDataModel resultDataModel = null)
        {
            
            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = resultDataModel
            };
        }
    }
}
