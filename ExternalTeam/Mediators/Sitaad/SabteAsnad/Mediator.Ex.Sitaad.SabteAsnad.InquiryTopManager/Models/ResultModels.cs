using Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels;
using ResultData=Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, string resultMessage = null, string number = null, TheCCompanyResponse response = null)
        {
            if (message is null) return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response, resultMessage, number)
            };
        }

        public static Result CreateUnSuccess(Message message, TheCCompanyResponse response = null, string number = null)
        {
            if (message is null) return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response, number: number)
            };
        }
    }
}
