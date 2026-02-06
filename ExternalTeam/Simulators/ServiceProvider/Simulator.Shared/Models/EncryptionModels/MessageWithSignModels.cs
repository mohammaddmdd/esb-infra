using System;
using System.Runtime.Serialization;

namespace Simulator.Shared.Models.EncryptionModels
{
    [Serializable]
    public class MessageWithSign
    {
        public byte[] OriginalMessage { get; set; }

        public byte[] SignedMessage { get; set; }

        public static MessageWithSign Set(byte[] originalMessage, byte[] signedMessage)
        {
            return new MessageWithSign
            {
                OriginalMessage = originalMessage,
                SignedMessage = signedMessage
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
