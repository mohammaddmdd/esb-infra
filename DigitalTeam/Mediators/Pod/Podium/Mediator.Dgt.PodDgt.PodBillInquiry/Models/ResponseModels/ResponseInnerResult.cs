

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        public long? Status { get; set; }

        public string Message { get; set; }

        public ResponsePodInvoiceBill Data { get; set; }

    }
}
