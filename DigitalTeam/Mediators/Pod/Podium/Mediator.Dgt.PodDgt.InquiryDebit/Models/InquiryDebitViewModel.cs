using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models
{
    public class InquiryDebitViewModel
    {
        public Response Response { get; set; }

        public Message Message { get; set; }

        public ResponseInquiryDebitResult InquiryDebit { get; set; }

        public ProviderResponse Provider { get; set; }

        public static InquiryDebitViewModel Create(Message message, string errorCode, string providerMessage)
        {
            if (message == null)
                return null;

            return new InquiryDebitViewModel()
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
