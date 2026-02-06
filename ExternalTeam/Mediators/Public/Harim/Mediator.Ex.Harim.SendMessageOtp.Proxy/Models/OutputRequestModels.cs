using System.Collections.Generic;

namespace Mediator.Ex.Harim.SendMessageOtp.Proxy.Models
{
    public class OutputRequest
    {
        public string MessageBody { get; set; }
        public List<string> Identities { get; set; }
        public int IdentityType { get; set; }
        public string BotId { get; set; }
        public string ContactType { get; set; }
        public static OutputRequest Create(InputRequest inputRequest, string botId, int identityType, string contactType, string otp)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                MessageBody = otp,
                Identities = new List<string> { inputRequest.MobileNumber },
                IdentityType = identityType,
                BotId = botId,
                ContactType = contactType
            };
        }
    }
}
