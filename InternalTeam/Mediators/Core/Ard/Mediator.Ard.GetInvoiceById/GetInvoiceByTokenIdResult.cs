using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ard.GetInvoiceByTokenId
{
    public class GetInvoiceByTokenIdResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ArdPaymentInvoiceModel ResultData { get; set; }
        public int RsCode { get; set; }
    }
}
