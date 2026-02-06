using System.Security.Cryptography;

namespace ServiceBus.ApiGateway.Core.Business.TokenCryptography
{
    public class RsaOeap256KeyManagement : IKeyManageMent
    {
        public byte[] UnWrap(byte[] encryptedCek, object key, int cekSizeBits)
        {
            var privateKey = Ensure.Type<RSA>(key, "RsaKeyManagement algorithm expects key to be of RSA type.");

            return privateKey.Decrypt(encryptedCek, RSAEncryptionPadding.OaepSHA256);
        }
    }

}
