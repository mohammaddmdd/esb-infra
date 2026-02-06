using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.Podium.SetOrder.Models
{
    public class SetOrderViewModel
    {
        public Message Message { get; set; }
        public ResponseInnerResult InnerResult { get; set; }

    }
}
