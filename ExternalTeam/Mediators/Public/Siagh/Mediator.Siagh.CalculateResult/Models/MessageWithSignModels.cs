using System;
using System.Runtime.Serialization;

namespace Mediator.Siagh.CalculateResult.Models
{
    [Serializable]
    public class MessageWithSign
    {
        public byte[] originalMessage { get; set; }

        public byte[] signedMessage { get; set; }

        public static MessageWithSign Set(byte[] originalMessage, byte[] signedMessage)
        {
            return new MessageWithSign
            {
                originalMessage = originalMessage,
                signedMessage = signedMessage
            };
        }
    }

    class MessageWithSignBinder : SerializationBinder
    {
        public override Type BindToType(string assemblyName, string typeName)
        {
            return typeof(MessageWithSign);
        }
    }
}
