using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public class EncoderDecoderHandler
    {
        private readonly IAesCryptography _cryptographyService;
        public EncoderDecoderHandler(IAesCryptography cryptographyService)
        {
            _cryptographyService = cryptographyService;
        }

        public string EncodePassword(string plainPassword, string key)
        {
            (byte[] aesKey, byte[] aesIv) = CalculateKey(key);
            var plainTextAsBytes = Encoding.UTF8.GetBytes(plainPassword);

            var EncryptedPass = _cryptographyService.Encrypt(plainTextAsBytes, aesKey, aesIv);

            return Cryptography.ByteArrayToHexString(EncryptedPass);
        }

        private (byte[] aesKey, byte[] aesIv) CalculateKey(string key)
        {
            byte[] hashedKey;
            using (var sha256Hash = SHA256.Create())
            {
                hashedKey = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(key));
            }

            var ff1 = Cryptography.ByteArrayToHexString(hashedKey);
            char[] charArray = ff1.ToCharArray();
            Array.Reverse(charArray);
            var aesKeyStr = new string(charArray);

            var aesKey = Cryptography.HexStringToByteArray(aesKeyStr);
            var aesIv = hashedKey.Take(16).ToArray();

            return (aesKey, aesIv);
        }

        public string DecodeRaw(string encodedStr, string key)
        {
            try
            {
                if (string.IsNullOrEmpty(encodedStr))
                    return null;
                (byte[] aesKey, byte[] aesIv) = CalculateKey(key);

                var decodedPassAsBytes = _cryptographyService.Decrypt(Cryptography.HexStringToByteArray(encodedStr), aesKey, aesIv);
                var decodedPass = Encoding.UTF8.GetString(decodedPassAsBytes);

                return decodedPass;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
