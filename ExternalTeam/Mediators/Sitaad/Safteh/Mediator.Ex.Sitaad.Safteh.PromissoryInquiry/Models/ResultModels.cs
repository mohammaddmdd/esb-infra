using Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public List<string> ErrorList { get; set; }

        public static Result Create(Message message, Info info = null, List<string> errorList = null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)Shared.RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(info),
                ErrorList = errorList
            };
        }
    }
}