using System;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class TransferMessage
    {
        public byte[] EncryptedKey { get; set; }

        public byte[] EncryptedSignedMessage { get; set; }     

        public static TransferMessage Set(string encKey,string encSingnMsg)
        {
            if (string.IsNullOrWhiteSpace(encKey) || string.IsNullOrWhiteSpace(encSingnMsg))
                return null;

            return new TransferMessage
            {
                EncryptedKey= Convert.FromBase64String(encKey),
                EncryptedSignedMessage= Convert.FromBase64String(encSingnMsg)
            };
        }
        public static TransferMessage Set(TransferMessageForEncrypt model)
        {
            return new TransferMessage
            {
                EncryptedKey = Convert.FromBase64String(model.EncryptedKey),
                EncryptedSignedMessage = Convert.FromBase64String(model.EncryptedSignedMessage),
            };
        }
    }

    public class TransferMessageForEncrypt
    {
        public string EncryptedKey { get; set; }

        public string EncryptedSignedMessage { get; set; }

        public static TransferMessageForEncrypt Set(byte[] encKey, byte[] encSingnMsg)
        {
            return new TransferMessageForEncrypt
            {
                EncryptedKey = Convert.ToBase64String(encKey),
                EncryptedSignedMessage = Convert.ToBase64String(encSingnMsg)
            };
        }
    }
}
