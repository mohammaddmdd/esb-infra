using System;

namespace Mediator.ExceptionHandler.V11.Models
{
    public class TransferMessage
    {
        public byte[] encryptedKey { get; set; }

        public byte[] encryptedSignedMessage { get; set; }

        public static TransferMessage Set(string encKey, string encSingnMsg)
        {
            if (string.IsNullOrWhiteSpace(encKey) || string.IsNullOrWhiteSpace(encSingnMsg))
                return null;

            return new TransferMessage
            {
                encryptedKey = Convert.FromBase64String(encKey),
                encryptedSignedMessage = Convert.FromBase64String(encSingnMsg)
            };
        }
    }

    public class TransferMessageForEncrypt
    {
        public string encryptedKey { get; set; }

        public string encryptedSignedMessage { get; set; }

        public static TransferMessageForEncrypt Set(byte[] encKey, byte[] encSingnMsg)
        {
            return new TransferMessageForEncrypt
            {
                encryptedKey = Convert.ToBase64String(encKey),
                encryptedSignedMessage = Convert.ToBase64String(encSingnMsg)
            };
        }
    }
}
