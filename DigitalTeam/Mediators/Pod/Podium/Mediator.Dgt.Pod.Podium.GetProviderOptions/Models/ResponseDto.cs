using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models
{
    public class ResponseDto
    {
        public Message Message { get; set; }

        public ResponseInnerResult ResponseInnerResult { get; set; }
    }
}
