using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.GetGroupDepositAmount.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultData> ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(bool isSuccess, Message message, List<ResultData> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel
            }.ToJson();
        }
    }

    public class ResultData
    {
        public List<DepositInfo> DepositInfoList { get; set; }

        public string DepositNumber { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
    }

    public class DepositInfo
    {
        public string CurrencyName { get; set; }
        public string CurrencyISOCode { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public string BlockedAccountAmount { get; set; }
        public string InterestBlockedAccountAmount { get; set; }
        public string TotalAvailableAmount { get; set; }
    }
}
