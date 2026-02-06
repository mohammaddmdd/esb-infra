using System.Collections.Generic;

namespace Mediator.Ex.PodChat.SendMessage.Proxy.Models
{
    public class CreateThreadSendMessagePodChat
    {
        public string MessageBody { get; set; }

        public List<string> Identities { get; set; }

        public int IdentityType { get; set; }

        public string BotId { get; set; }

        public string ContactType { get; set; }

        public string SmsBody { get; set; }

        public static CreateThreadSendMessagePodChat Create(InputRequest inputRequest, int podChatIdentityType, string botId, string contactType)
        {
            if (inputRequest == null)
                return null;

            return new CreateThreadSendMessagePodChat
            {
                Identities = inputRequest.MobileNumbers,
                MessageBody = inputRequest.MessageBody,
                IdentityType = podChatIdentityType,
                BotId = botId,
                ContactType = contactType
            };
        }

        public static CreateThreadSendMessagePodChat Create(InputRequest inputRequest, int podChatIdentityType, string botId, string contactType, string smsBody)
        {
            if (inputRequest == null)
                return null;

            return new CreateThreadSendMessagePodChat
            {
                Identities = inputRequest.MobileNumbers,
                MessageBody = inputRequest.MessageBody,
                IdentityType = podChatIdentityType,
                BotId = botId,
                ContactType = contactType,
                SmsBody = smsBody
            };
        }
    }
}
