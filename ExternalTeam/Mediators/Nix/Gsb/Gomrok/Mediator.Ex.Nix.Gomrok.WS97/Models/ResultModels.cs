using ESBResultData = Mediator.Ex.Nix.Gomrok.WS97.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Nix.Gomrok.WS97.Shared;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS97.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ESBResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Response response = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ESBResultData.Create(traceId, response)
            };
        }
    }
}
