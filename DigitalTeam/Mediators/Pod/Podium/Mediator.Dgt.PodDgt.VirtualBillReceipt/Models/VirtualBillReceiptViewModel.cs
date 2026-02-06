using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.PodDgt.VirtualBillReceipt.Models
{
    public class VirtualBillReceiptViewModel
    {
        public Response Response { get; set; }

        public Message Message { get; set; }

        public ProviderResponse Provider { get; set; }

        public static VirtualBillReceiptViewModel Create(Message message, string errorCode, string providerMessage)
        {
            if (message == null)
                return null;

            return new VirtualBillReceiptViewModel()
            {
                Message = message,
                Provider = new ProviderResponse
                {
                    ErrorCode = errorCode,
                    Message = providerMessage,
                }
            };
        }
    }
}
