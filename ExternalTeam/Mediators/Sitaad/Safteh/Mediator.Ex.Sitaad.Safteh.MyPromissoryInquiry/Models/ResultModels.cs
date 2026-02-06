
using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models.SubModels;
using Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Shared;
using EsbResultData = Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models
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
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(info),
                ErrorList = errorList
            };
        }
    }
}