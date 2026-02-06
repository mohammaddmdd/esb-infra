using System;
using JsonWebToken;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Shares;

namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Helpers
{
    public static class EncryptionHelper
    {
        public static string Encrypt(string data, long iat, string publicKey)
        {
            var payload = new Dictionary<string, object>()
                {
                    { MediatorConst.Data, data },
                    { MediatorConst.Iat, iat },
                };

            var token = JwtEncryption(payload, CreateOaepEncoding(publicKey));
            return token;
        }

        #region PRIVATE METHODS
        private static string CreateOaepEncoding(string pemPublicKey)
        {
            const string KEY_HEADER = "-----BEGIN PUBLIC KEY-----\n";
            const string KEY_FOOTER = "\n-----END PUBLIC KEY-----";
            return KEY_HEADER + string.Join("\n", SplitByLength(pemPublicKey, 64)) + KEY_FOOTER;
        }

        private static List<string> SplitByLength(string str, int maxLength)
        {
            int index = 0;
            var strArray = new List<string>();
            while (index + maxLength < str.Length)
            {
                strArray.Add(str.Substring(index, maxLength));
                index += maxLength;
            }
            strArray.Add(str.Substring(index));
            return strArray;
        }

        private static string JwtEncryption(Dictionary<string, object> payload, string publicKey)
        {
            try
            {
                // Generates the symmetric key for AES encryption with the algorithm 'A256GCMKW'
                var asymmetricJwkKey = AsymmetricJwk.FromPem(publicKey);
                string jsonPayload = JsonConvert.SerializeObject(payload);

                var asyDescriptorPlainText = new PlaintextJweDescriptor(asymmetricJwkKey, KeyManagementAlgorithm.EcdhEsA256KW, EncryptionAlgorithm.A256Gcm)
                {
                    Payload = jsonPayload
                };

                // The descriptor sets the 'alg' with value 'A256GCMKW' and 'enc' with value 'A128CBC-HS256'
                var writer = new JwtWriter();
                var token = writer.WriteTokenString(asyDescriptorPlainText);

                return token;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static string JweEncryption(Dictionary<string, object> payload, string publicKey)
        {
            try
            {
                // Generates the symmetric key for AES encryption with the algorithm 'A256GCMKW'
                var asymmetricJwkKey = AsymmetricJwk.FromPem(publicKey);
                string jsonPayload = JsonConvert.SerializeObject(payload);

                var asyDescriptorPlainText = new PlaintextJweDescriptor(asymmetricJwkKey, KeyManagementAlgorithm.EcdhEsA256KW, EncryptionAlgorithm.A256Gcm)
                {
                    Payload = jsonPayload
                };

                // The descriptor sets the 'alg' with value 'A256GCMKW' and 'enc' with value 'A128CBC-HS256'
                var writer = new JwtWriter();
                var token = writer.WriteTokenString(asyDescriptorPlainText);

                return token;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
