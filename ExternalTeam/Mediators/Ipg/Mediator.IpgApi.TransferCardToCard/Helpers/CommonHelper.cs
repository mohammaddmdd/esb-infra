using System;
using System.Text;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using Mediator.IpgApi.TransferCardToCard.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.IpgApi.TransferCardToCard.Helpers
{
    public class CommonHelper
    {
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
                throw new MediatorException("ErrorEncryptData", (int)RsCodeType.UnknownError);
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
                throw new MediatorException("ErrorHashSha256", (int)RsCodeType.UnknownError);
            }
        }

        public static string MaskData(string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }

        public static string GetValStaticOrApiOption(DispatcherMessage dispatcherMessage, string key)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
                val = dispatcherMessage.ApiOptions[key];

            return val;
        }
    }
}
