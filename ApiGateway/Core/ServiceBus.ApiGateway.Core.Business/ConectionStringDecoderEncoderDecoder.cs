using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business
{
    public class ConectionStringDecoderEncoderDecoder
    {
        private readonly IAesCryptography _cryptographyService;
        private readonly ILogger<ConectionStringDecoderEncoderDecoder> _logger;
        public ConectionStringDecoderEncoderDecoder(IAesCryptography cryptographyService, ILogger<ConectionStringDecoderEncoderDecoder> logger)
        {
            _cryptographyService = cryptographyService;
            _logger = logger;
        }

        public string Decode(string connectionString, string key)
        {
            try
            {
                var parts = connectionString.Split(';').ToList();
                var passwordIndex = -1;
                for (int i = 0; i < parts.Count; i++)
                    if (parts[i].Contains("Password"))
                        passwordIndex = i;

                parts[passwordIndex] = parts[passwordIndex].Replace(" ", "");
                var encodedPass = parts[passwordIndex].Replace("Password=", "");

                (byte[] aesKey, byte[] aesIv) = CalculateKey(key);

                var decodedPassAsBytes = _cryptographyService.Decrypt(Cryptography.HexStringToByteArray(encodedPass), aesKey, aesIv);
                var decodedPass = Encoding.UTF8.GetString(decodedPassAsBytes);

                parts[passwordIndex] = $"Password={decodedPass}";
                return string.Join(";", parts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InvalidConnectionString : {connectionString} - {ex.Message}");
                return connectionString;
            }
        }

        public string EncodePassword(string plainPassword, string key)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
                return null;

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
                _logger.LogError(ex, $"Invalid string for decode : {encodedStr} - {ex.Message}");
                return null;
            }

        }

    }
}
