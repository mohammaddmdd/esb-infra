using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Helpers
{
    public static class ExtensionMethods
    {
        public static string SignSHA256(this string dataToSign, string privateKey, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(privateKey))
                return null;

            string result = null;
            try
            {
                RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
                rSACryptoServiceProvider.FromXmlString(privateKey);

                byte[] signed = rSACryptoServiceProvider.SignData(Encoding.UTF8.GetBytes(dataToSign), new SHA256CryptoServiceProvider());
                result = Convert.ToBase64String(signed);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Exception_SignSHA256", ex);
            }

            return result;
        }

        public static string HashSHA1(this string data, ILogger logger)
        {
            string result = null;
            try
            {
                using (SHA1Managed sha1 = new SHA1Managed())
                {
                    var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(data));
                    var stringBuilder = new StringBuilder(hash.Length * 2);

                    foreach (byte byteHash in hash)
                    {
                        stringBuilder.Append(byteHash.ToString("X2"));
                    }
                    return stringBuilder.ToString();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Exception_Hash_SHA1", ex);
            }

            return result;
        }
    }
}