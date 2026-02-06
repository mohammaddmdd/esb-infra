using System;
using System.Security.Cryptography;
using System.Text;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class EncryptionUtil : IEncryptionUtil
    {
        public string AesDecrypt(string data, string key)
        {
            byte[] toDecryptArry = Convert.FromBase64String(data);
            byte[] keyArry = Encoding.UTF8.GetBytes(key);
            AesCryptoServiceProvider aes = GetAesProvider(keyArry);
            ICryptoTransform cTransform = aes.CreateDecryptor();
            byte[] decrypted = cTransform.TransformFinalBlock(toDecryptArry, 0, toDecryptArry.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
        public string AesEncrypt(string data, string key)
        {
            byte[] toEncryptArry = Encoding.UTF8.GetBytes(data);
            byte[] keyArry = Encoding.UTF8.GetBytes(key);
            AesCryptoServiceProvider aes = GetAesProvider(keyArry);
            ICryptoTransform cTransform = aes.CreateEncryptor();
            byte[] encrypted = cTransform.TransformFinalBlock(toEncryptArry, 0, toEncryptArry.Length);
            return Convert.ToBase64String(encrypted);
        }

        private AesCryptoServiceProvider GetAesProvider(byte[] keyArry)
        {
            AesCryptoServiceProvider aes = new AesCryptoServiceProvider
            {
                Key = keyArry,
                Mode = CipherMode.CBC,
                Padding = PaddingMode.PKCS7
            };
            aes.IV = new byte[aes.BlockSize / 8];
            for (int i = 0; i < aes.IV.Length; i++)
                aes.IV[i] = keyArry[i];
            return aes;
        }
    }
}
