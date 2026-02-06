using System;
using System.Collections.Generic;
using System.Text;

namespace SiaghSignApp.Models
{
    public class TransferMessage
    {
        public byte[] EncryptedKey { get; set; }

        public byte[] EncryptedSignedMessage { get; set; }

        public static TransferMessage Set(string encKey, string encSingnMsg)
        {
            if (string.IsNullOrEmpty(encKey) || string.IsNullOrEmpty(encSingnMsg))
                return null;

            return new TransferMessage
            {
                EncryptedKey = Encoding.UTF8.GetBytes(encKey),
                EncryptedSignedMessage = Encoding.UTF8.GetBytes(encSingnMsg)
            };
        }

        public static TransferMessage Set(byte[] encKey, byte[] encSingnMsg)
        {          
            return new TransferMessage
            {
                EncryptedKey = encKey,
                EncryptedSignedMessage = encSingnMsg
            };
        }

        public static TransferMessage Set(TransferMessageForEncrypt model)
        {
            return new TransferMessage
            {
                EncryptedKey= Convert.FromBase64String( model.EncryptedKey),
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
