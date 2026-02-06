using System.Collections.Generic;

namespace Mediator.Ex.PodChat.SendMessage.Harim.Order.Models
{
    public class CreateThreadSendMessageEncInputRequest
    {
        public string MessageBody { get; set; }

        public List<string> Identities { get; set; }

        public int IdentityType { get; set; }

        public string PublicKey { get; set; }

        public string KeyId { get; set; }

        public string PodChatBotType { get; set; }

        internal static CreateThreadSendMessageEncInputRequest Create(string body, InternalEsbResult internalResponse,string podChatBot,int podChatIdentityType)
        {                              
            return new CreateThreadSendMessageEncInputRequest
            {
                Identities = new List<string>{ internalResponse.UserIdentity },
                MessageBody = body,
                PublicKey = internalResponse.PublicKey,
                KeyId = internalResponse.KeyId,
                IdentityType = podChatIdentityType,
                PodChatBotType = podChatBot
            };
        }
    }
}
