using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Pol.GetPolPayCustomerAccount.Models.SubModels.ResultData;

namespace Mediator.Pol.GetPolPayCustomerAccount.Models
{
    public interface IResultModel
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
        List<ErrorItem> ErrorList { get; set; }
    }

    public class Result : IResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static IResultModel CreateSuccess(Message message, Response response = null)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }

        public static IResultModel CreateFailed(Message message)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage
            };
        }
    }
}
