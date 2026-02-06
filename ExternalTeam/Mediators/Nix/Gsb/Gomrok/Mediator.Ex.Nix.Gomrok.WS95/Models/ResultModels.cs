using ResultData = Mediator.Ex.Nix.Gomrok.WS95.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Nix.Gomrok.WS95.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS95.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Data data = null, string traceId = null, string warning = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Create(data, traceId, warning)
            };
        }
    }
}
