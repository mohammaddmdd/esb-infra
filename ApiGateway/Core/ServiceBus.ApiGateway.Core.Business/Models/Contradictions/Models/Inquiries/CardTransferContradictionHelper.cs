using Microsoft.Extensions.Logging;
using System;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.Inquiries
{
    public static class CardTransferContradictionHelper
    {
        public static string GetPrivateKey(string keyContainerName, ILogger logger)
        {
            try
            {
                string privateKey;
                var cs = new CspParameters { KeyContainerName = keyContainerName };
                using (var rsa = new RSACryptoServiceProvider(cs))
                    privateKey = rsa.ToXmlString(true);
                return privateKey;
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                return string.Empty;

            }
        }
        public static string MaskData(string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }

        public static string HashSha256(string data, ILogger logger)
        {
            try
            {
                using (var sha256Hash = SHA256.Create())
                {
                    var bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(data));
                    var builder = new StringBuilder();
                    foreach (var b in bytes)
                        builder.Append(b.ToString("x2"));
                    return builder.ToString();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                return string.Empty;
            }
        }

        public static string EncryptData(string data, string key, ILogger logger)
        {
            try
            {
                byte[] encryptedData;
                var byteData = Encoding.UTF8.GetBytes(data);
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(key);
                    encryptedData = rsa.Encrypt(byteData, false);
                }
                return Convert.ToBase64String(encryptedData);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message, ex);
                return string.Empty;
            }

        }

    }
}
