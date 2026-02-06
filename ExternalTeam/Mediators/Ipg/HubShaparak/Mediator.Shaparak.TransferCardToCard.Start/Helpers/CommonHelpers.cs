using Mediator.Shaparak.TransferCardToCard.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.Shaparak.TransferCardToCard.Start.Helpers
{
    public class CommonHelpers
    {
        public static string GetValStaticOrApiOption(DispatcherMessage dispatcherMessage, string key)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
                val = dispatcherMessage.ApiOptions[key];

            return val;
        }
       
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else return null;
        }
        public static string Decrypt(string dataPropertyName, string encryptedData, string privateKey, List<Errors> errorList)
        {
            try
            {
                byte[] decryptedData;
                byte[] encryptedByteArray = Convert.FromBase64String(encryptedData);
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(privateKey);
                    decryptedData = rsa.Decrypt(encryptedByteArray, RSAEncryptionPadding.Pkcs1);
                }
                return Encoding.UTF8.GetString(decryptedData);
            }
            catch (Exception ex)
            {
                var errorItem = Errors.Create(16, "Data encryption is wrong", string.Empty, string.Empty, dataPropertyName + "Cryptogram");
                errorList.Add(errorItem);
            }
            return string.Empty;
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

        public static string MaskCardNumber(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return string.Empty;

            if (data.Length < 4)
                return new string('*', data.Length);

            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }
    }
}
