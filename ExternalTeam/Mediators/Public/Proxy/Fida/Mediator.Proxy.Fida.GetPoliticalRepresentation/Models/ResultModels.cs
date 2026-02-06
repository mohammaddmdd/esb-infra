using FidaResultData = Mediator.Proxy.Fida.GetPoliticalRepresentation.Models.SubModels.FidaResultData;
using Mediator.Proxy.Fida.GetPoliticalRepresentation.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Proxy.Fida.GetPoliticalRepresentation.Models
{
    public class Result
    {
        public string EndPointResponse { get; set; }

        public string ResultData { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public static Result Create(Message message, NixResultData response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                EndPointResponse = response is null ? string.Empty : FidaResultData.Create(response).ToSafeJson(),
                ResultData = response is null ? string.Empty : FidaResultData.Create(response).ToSafeJson(),
                Message = message.FaMessage,
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
            };
        }
    }
}
