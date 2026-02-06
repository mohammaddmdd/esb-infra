using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.TokenCryptography
{
    public class Jwt
    {

        /// incompelete implementation of 
        /// https://github.com/dvsekhvalnov/jose-jwt
       public static byte[] DecryptByte(string token, object rsa, JweAlgorithm algorithm, JweEncryption encryption, RSAParameters rsaParameter)
        {
            var tokenParts = token.Split('.');
            byte[] plainText;
            if (tokenParts.Count() == 5)
            {
                var header = Base64Url.Decode(tokenParts[0]);
                var enryptedCek = Base64Url.Decode(tokenParts[1]);
                var iV = Base64Url.Decode(tokenParts[2]);
                var cipherPayload = Base64Url.Decode(tokenParts[3]);
                var authTag = Base64Url.Decode(tokenParts[4]);

                IKeyManageMent keys = new RsaOeap256KeyManagement();
                IJweAlgorithm enc = new AesCbcHmacEncryption(new HmacUsingSha("SHA512"), 512);

                byte[] cek = keys.UnWrap(enryptedCek, rsa, enc.KeySize);
                byte[] aad = Encoding.UTF8.GetBytes(Serialize(header));
                plainText = enc.Decrypt(aad, cek, iV, cipherPayload, authTag);
            }
            else
            {
                var header = Base64Url.Decode(tokenParts[0]);
                var signature = Base64Url.Decode(tokenParts[2]);
                var input = Encoding.UTF8.GetBytes(tokenParts[0] + '.' + tokenParts[1]);
                IJwsAlgorithm sign = new Sha256UsingRsa("SHA256");
                if (sign.Verify(signature, input, rsaParameter))
                    plainText = Base64Url.Decode(tokenParts[1]);
                else
                    throw new Exception("invalid Signature");
            }
            return plainText;
        }
        private static string Serialize(params byte[][] parts)
        {
            var builder = new StringBuilder();

            foreach (var part in parts)
            {
                builder.Append(Base64Url.Encode(part)).Append(".");
            }

            builder.Remove(builder.Length - 1, 1);

            return builder.ToString();
        }

    }

}
