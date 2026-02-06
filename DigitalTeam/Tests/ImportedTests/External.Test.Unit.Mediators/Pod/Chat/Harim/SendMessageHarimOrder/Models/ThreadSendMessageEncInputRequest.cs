using Mediator.Ex.PodChat.SendMessage.Harim.Order.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder.Models
{
    public class ThreadSendMessageEncInputRequest
    {
        public string MessageBody { get; set; }
        public List<string> Identities { get; set; }
        public int IdentityType { get; set; }
        public string PublicKey { get; set; }
        public string KeyId { get; set; }
        public string PodChatBotType { get; set; }

        internal static object Create(GenerateOtpResponse validOtpModel, InternalPodPublicKeyResponse internalPodPublicKey, string podChatBotType, int identityType, string otpDescription)
        {
            if (validOtpModel == null || internalPodPublicKey == null)
                return null;

            var internalResultData = internalPodPublicKey.ResultData.First();
            return new CreateThreadSendMessageEncInputRequest
            {
                Identities = new List<string> { internalResultData.UserIdentity },
                MessageBody = string.Format(otpDescription, validOtpModel.Otp),
                PublicKey = internalResultData.PublicKey,
                KeyId = internalResultData.KeyId,
                IdentityType = identityType,
                PodChatBotType = podChatBotType
            };
        }
    }
}
