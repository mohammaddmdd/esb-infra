using System;
using System.Text;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Helpers
{
    public static class CommonTest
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
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error GetPrivateKey", 0);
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
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error EncryptData", 0);
            }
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
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error HashSha256", 0);
            }
        }

        public static string MaskData(string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }

        public static DateTime? GetLocalTimeFromUtcByMilliSec(this string input)
        {
            var milliseconds = input.ToSafeLong();
            if (milliseconds == 0)
                return null;
            return (new DateTime(1970, 1, 1)).AddMilliseconds(milliseconds).ToLocalTime();
        }
    }
}
