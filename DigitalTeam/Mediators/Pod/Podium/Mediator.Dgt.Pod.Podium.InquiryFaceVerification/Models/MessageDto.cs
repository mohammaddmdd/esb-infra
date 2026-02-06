using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models
{
    public class MessageDto
    {
        public Message Message { get; set; }

        public ProviderResponse Provider { get; set; }

        public ResponseInnerResult ResponseInnerResult { get; set; }

        public ResponseAiResult ResponseAiResult { get; set; }

        public static MessageDto Create(Message message, string errorCode, string duplicateSourceName, string providerMessage)
        {
            if (message == null)
                return null;

            return new MessageDto()
            {
                Message = message,
                Provider = new ProviderResponse
                {
                    ErrorCode = errorCode,
                    Message = providerMessage,
                    DuplicateSourceName = duplicateSourceName
                }
            };
        }
    }
}
