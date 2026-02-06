using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models
{
    public class ResponseDto
    {
        public Message Message { get; set; }

        public ResponseInnerResultQuotes ResponseInnerResultQuotes { get; set; }
    }
}
