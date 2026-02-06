using SiaghSignApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SiaghSignApp.CommonHelper
{
    public class RSAAESEncryption
    {
        public async Task<EncryptedMessage> EncryptData(byte[] original, string rsaPublicKey, byte[] aesKey, byte[] iv)
        {
            var encryptedMessage = new EncryptedMessage
            {
                AesIv = iv
            };

            // Encrypt data with AES and AES Key with RSA
            encryptedMessage.EncryptedData = AESEncryption.Encrypt(original, aesKey, encryptedMessage.AesIv);
            encryptedMessage.EncryptedAesKey = RSAEncryption.Encrypt(aesKey, rsaPublicKey);

            return encryptedMessage;
        }

        public async Task<byte[]> DecryptData(EncryptedMessage message, string rsaPrivateKey)
        {
            var aesKey = RSAEncryption.Decrypt(message.EncryptedAesKey, rsaPrivateKey);

            return AESEncryption.Decrypt(message.EncryptedData, aesKey, message.AesIv);
        }
    }
}
