using Mediator.Proxy.Fida.GetLegalPerson.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Proxy.Fida.GetLegalPerson.Models
{
    public class Result
    {
        public string EndPointResponse { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string ResultData { get; set; }

        public static Result Create(Message message,NixResultData response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                EndPointResponse = response is null ? null : response.ToSafeJson(),
                ResultData = response is null ? null : response.ToSafeJson(),
                Message = message.FaMessage,
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
            };
        }
    }
}
