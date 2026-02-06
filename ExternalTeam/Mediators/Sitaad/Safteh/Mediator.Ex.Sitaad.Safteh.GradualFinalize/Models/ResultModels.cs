using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.GradualFinalize.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.Safteh.GradualFinalize.Shared;
using EsbResultData = Mediator.Ex.Sitaad.Safteh.GradualFinalize.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Safteh.GradualFinalize.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Info response = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(response)
            };
        }
    }
}