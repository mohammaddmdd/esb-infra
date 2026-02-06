using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.ViewLatinDepositTransaction.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static ResultModel CreateSuccess(Message message, LatinDepositTransactionInfoVO latinDepositTransaction )
        {
            return new ResultModel
            {

                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message =  message.FaMessage,
                ResultData =  ResultDataModel.Create(latinDepositTransaction)
            };
        }

        public static ResultModel CreateFailed(Message message , string errorMessage)
        {
            return new ResultModel
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = string.IsNullOrEmpty(errorMessage) ? message.FaMessage : errorMessage,
            };
        }
    }
}
