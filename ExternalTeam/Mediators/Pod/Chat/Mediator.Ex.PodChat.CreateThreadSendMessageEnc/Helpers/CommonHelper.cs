using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Helpers
{
    public static class CommonHelper
    {
        public static ErrorItemWithValue GetErrorItem(int rsCodeType, string propertyName, object propertyValue)
        {
            return new ErrorItemWithValue
            {
                Code = rsCodeType,
                ParamName = propertyName,
                ParamPath = propertyName,
                Values = new List<object> { propertyValue }
            };
        }

        public static string RsaEncrypt(string data, string key, ILogger logger)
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
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Encryption", 0);
            }
        }
    }
}
