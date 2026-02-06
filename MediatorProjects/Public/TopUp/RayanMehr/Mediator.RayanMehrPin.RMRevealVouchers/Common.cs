using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.RayanMehrPin.RMRevealVouchers
{
    public static class Common
    {       
        public static string Decrypt(string encryptedData, string privateKey, ILogger logger)
        {
            try
            {
                byte[] plainBytes;
                var encryptedByteArray = Convert.FromBase64String(encryptedData);
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(privateKey);
                    plainBytes = rsa.Decrypt(encryptedByteArray, false);
                }
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Decryption", 0);
            }
        }

        public static string Encrypt(string data, string key, ILogger logger)
        {
            try
            {
                byte[] cipherBytes;
                var byteData = Encoding.UTF8.GetBytes(data);
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(key);
                    cipherBytes = rsa.Encrypt(byteData, false);
                }
                return Convert.ToBase64String(cipherBytes);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Encryption", 0);
            }
        }
    }
}
