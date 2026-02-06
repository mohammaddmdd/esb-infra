using Mediator.Ex.Sitaad.Safteh.PromissoryCancel.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryCancel.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<string> ErrorList { get; set; }

        public static Result Create(Message message, Info info = null, List<string> errors = null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(info),
                ErrorList = errors
            };
        }
    }
}
