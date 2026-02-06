// Models/Result.cs
using Mediator.Ex.Sitaad.Gomrok.WS95.Models.SubModels;
using Mediator.Ex.Sitaad.Gomrok.WS95.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.Sitaad.Gomrok.WS95.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Gomrok.WS95.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Response response = null)
        {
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
