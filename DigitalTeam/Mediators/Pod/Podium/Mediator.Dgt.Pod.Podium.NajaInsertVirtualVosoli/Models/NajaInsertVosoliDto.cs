using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models
{
    public class NajaInsertVosoliDto
    {
        public Message Message { get; set; }

        public ProviderResponse Provider { get; set; }

        public static NajaInsertVosoliDto Create(Message message, string errorCode, string duplicateSourceCode, string providerMessage)
        {
            if (message == null)
                return null;

            return new NajaInsertVosoliDto()
            {
                Message = message,
                Provider = new ProviderResponse
                {
                    ErrorCode = errorCode,
                    Message = providerMessage,
                    DuplicateSourceCode = duplicateSourceCode
                }
            };
        }
    }
}