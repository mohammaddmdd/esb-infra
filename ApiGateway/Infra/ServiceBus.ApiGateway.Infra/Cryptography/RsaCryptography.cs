using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Cryptography
{
    public class RsaCryptography : IRsaCryptography
    {
        public byte[] Decrypt(byte[] dataToDecrypt, string privateKey)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKey);
                return rsa.Decrypt(dataToDecrypt, false);
            }
        }

        public byte[] Encrypt(byte[] dataToEncrypt, string publicKey)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKey);
                return rsa.Encrypt(dataToEncrypt, false);
            }
        }
    }
}