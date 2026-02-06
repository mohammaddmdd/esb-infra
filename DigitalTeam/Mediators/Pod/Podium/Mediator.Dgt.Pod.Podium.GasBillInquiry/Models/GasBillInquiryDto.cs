using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.Podium.GasBillInquiry.Models
{
    public class GasBillInquiryDto
    {
        public Message Message { get; set; }

        public ResponseInnerResult InnerResult { get; set; }
    }
}
