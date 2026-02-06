using SuccessResultData = Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels.SuccessResultData;
using Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;
using Mediator.Ex.Nix.SabteAhval.GetEstelam14.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public IResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, object exception = null, Return response = null, string traceId = null)
        {
            if (message is null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = SuccessResultData.Set(response, exception, traceId)
            };
        }


        public static Result UnsuccessCreate(Message message, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false,
                ResultData = UnsuccessResultData.Set(traceId)
            };
        }
    }
}
