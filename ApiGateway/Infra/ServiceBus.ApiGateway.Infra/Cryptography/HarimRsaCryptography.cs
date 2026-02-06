using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System.Security.Cryptography;

namespace ServiceBus.ApiGateway.Infra.Cryptography
{
    public class HarimRsaCryptography : IHarimRsaCryptography
    {
        public byte[] Encrypt(byte[] dataToEncrypt, string publicKey)
        {
            using (var rsa = new RSACng())
            {
                rsa.FromXmlString(publicKey);
                return rsa.Encrypt(dataToEncrypt, RSAEncryptionPadding.OaepSHA256);
            }
        }
        public byte[] Decrypt(byte[] dataToDecrypt, string privateKey)
        {
            using (var rsa = new RSACng())
            {
                rsa.FromXmlString(privateKey);
                return rsa.Decrypt(dataToDecrypt, RSAEncryptionPadding.OaepSHA256);
            }
        }
    }
}
