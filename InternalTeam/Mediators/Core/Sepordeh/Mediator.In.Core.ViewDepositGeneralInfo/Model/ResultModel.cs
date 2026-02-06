using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;

namespace Mediator.In.Core.ViewDepositGeneralInfo.Model
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel == null ? null : Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public string DepositTitle { get; set; }
        public string DepositTypeNumber { get; set; }
        public string OldAccountTypeNumber { get; set; }
        public bool IsSpecial { get; set; }
        public bool IsLongTerm { get; set; }
        public static Result Set(ResponseModel responseModel)
        {
            return new Result
            {
                DepositTitle = responseModel.DepositTitle,
                DepositTypeNumber = responseModel.DepositTypeNumber,
                OldAccountTypeNumber = responseModel.OtherValues?.GetValue("oldAccountTypeNumber"),
                IsSpecial= responseModel.IsSpecial,
                IsLongTerm = responseModel.IsLongTerm,
            };
        }
    }
}
