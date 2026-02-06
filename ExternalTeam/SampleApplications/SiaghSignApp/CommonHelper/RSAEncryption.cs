using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace SiaghSignApp.CommonHelper
{
    public class RSAEncryption
    {
        public static byte[] Decrypt(byte[] dataToDecrypt, string privateKey)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKey);
                return rsa.Decrypt(dataToDecrypt, false);
            }
        }

        public static byte[] Encrypt(byte[] dataToEncrypt, string publicKey)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKey);
                return rsa.Encrypt(dataToEncrypt, false);
            }
        }
    }
}
