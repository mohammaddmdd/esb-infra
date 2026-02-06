using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Security.Cryptography;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification.Helpers
{
    public static class CommonHelper
    {
        public static string SignData(string data, string key, ILogger logger)
        {
            try
            {
                byte[] encryptedData;
                var byteData = data.ConvertToBytes();
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(key);
                    encryptedData = rsa.SignData(byteData, HashAlgorithmName.SHA256);
                }
                return Convert.ToBase64String(encryptedData);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error SignData", 0);
            }
        }

        public static DateTime? GetLocalTimeFromUtcByMilliSec(this string input)
        {
            var milliseconds = input.ToSafeLong();
            if (milliseconds == 0)
                return null;
            return (new DateTime(1970, 1, 1)).AddMilliseconds(milliseconds).ToLocalTime();
        }

        public static string GetConfig(DispatcherMessage dispatcherMessage, string key)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
                val = dispatcherMessage.ApiOptions[key];

            return val;
        }
    }
}
