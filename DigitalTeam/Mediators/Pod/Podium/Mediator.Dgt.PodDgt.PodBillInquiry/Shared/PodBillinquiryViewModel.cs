using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.PodDgt.PodBillInquiry
{
    public class PodBillinquiryViewModel
    {
        public Response Response { get; set; }

        public Message Message { get; set; }

        public ResponseInnerResult BillInquiryData { get; set; }

        public bool IsSucccess { get; set; }
    }
}
