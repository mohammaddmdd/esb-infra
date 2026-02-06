using Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public List<string> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, Info info)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = EsbResultData.CreateSuccess(info)
            };
        }
        public static Result CreateUnsuccess(Message message, Info info = null, List<string> errorList = null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = EsbResultData.CreateUnsuccess(info),
                ErrorList = errorList
            };
        }
    }
}