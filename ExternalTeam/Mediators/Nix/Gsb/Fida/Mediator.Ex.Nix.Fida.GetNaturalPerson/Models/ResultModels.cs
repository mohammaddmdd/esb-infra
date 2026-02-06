using ResultData = Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels.ResultData;
using Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetNaturalPerson.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, Data data, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(data, traceId)
            };
        }

        public static Result CreateUnsuccess(Message message, Data data = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(data, traceId)
            };
        }
    }
}
