using Newtonsoft.Json;
using Mediator.Ex.Nix.Gomrok.WS93.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Nix.Gomrok.WS93.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Nix.Gomrok.WS93.Models.SubModels.ResultData;


namespace Mediator.Ex.Nix.Gomrok.WS93.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, DataModel data = null, string warnings = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(data, warnings, traceId)
            };
        }        
    }
}
