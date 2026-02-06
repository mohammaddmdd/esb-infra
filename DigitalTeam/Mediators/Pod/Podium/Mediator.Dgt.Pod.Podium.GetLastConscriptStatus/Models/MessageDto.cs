using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models
{
    public class MessageDto
    {
        public Message Message { get; set; }

        public ProviderResponse Provider { get; set; }

        public ResponseConscriptStatus ResponseInnerResult { get; set; }


        public static MessageDto Create(Message message, string result, string duplicateSourceName, string providerMessage)
        {
            if (message == null)
                return null;

            return new MessageDto()
            {
                Message = message,
                Provider = new ProviderResponse
                {
                    Result = result,
                    Message = providerMessage,
                    DuplicateSourceName = duplicateSourceName
                }
            };
        }


    }
}
