using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models.SubModels;
using ResultData = Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Info info = null)
        {
            if (message == null) return null;
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)Shared.RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(info)
            };
        }
    }
}