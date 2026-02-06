using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.Dgt.Pod.SSO.SignInWithSign.Helpers
{
    public static class ExtenstionMethods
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
    }
}
