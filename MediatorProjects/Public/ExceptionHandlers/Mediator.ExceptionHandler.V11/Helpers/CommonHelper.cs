using Mediator.ExceptionHandler.V11.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;

namespace Mediator.ExceptionHandler.V11.Helpers
{
    public static class CommonHelper
    {
        public static string ExtractData(JObject input, string propName)
        {
            input.TryGetValue(propName, StringComparison.OrdinalIgnoreCase, out var jToken);
            var prop = jToken?.Value<string>();
            return prop;
        }

        public static TransferMessageForEncrypt EncryptMessage(MessageWithSign messageWithSign, string publicKey, ILogger logger)
        {
            //var myMessageBytes = SerializeObjectToByte(messageWithSign, logger);
            var myMessageBytes = messageWithSign.ToJson().ConvertToBytes();
            var aesKey = GetAesKey(logger);
            var aesEncryptedMessage = AesEncrypt(myMessageBytes, aesKey, logger);
            var encrptedKey = EncryptData(aesKey, publicKey, logger);
            var transferMessage = TransferMessageForEncrypt.Set(encrptedKey, aesEncryptedMessage);
            return transferMessage;
        }

        public static MessageWithSign SignMessage(string originalMessage, string privateKey, ILogger logger)
        {
            MessageWithSign messageWithSign = null;
            try
            {
                var originalMessageBytes = originalMessage.ConvertToBytes();
                var singedMessage = SignData(originalMessageBytes, privateKey, logger);
                messageWithSign = MessageWithSign.Set(originalMessageBytes, singedMessage);
            }
            catch (Exception)
            {
            }

            return messageWithSign;
        }

        private static byte[] GetAesKey(ILogger logger, int keySize = 32)
        {
            try
            {
                var keyBytes = new byte[keySize];
                using var rng = new RNGCryptoServiceProvider();
                rng.GetBytes(keyBytes);
                return keyBytes;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }

        private static byte[] AesEncrypt(byte[] inputByte, byte[] key, ILogger logger)
        {
            try
            {
                using var aesAlg = Aes.Create();
                aesAlg.Key = key;
                aesAlg.Mode = CipherMode.ECB;
                aesAlg.Padding = PaddingMode.PKCS7;

                using ICryptoTransform encryptor = aesAlg.CreateEncryptor();
                var ciphertextBytes = encryptor.TransformFinalBlock(inputByte, 0, inputByte.Length);

                return ciphertextBytes;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }

        private static byte[] EncryptData(byte[] data, string publicKey, ILogger logger)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(publicKey);
                byte[] encryptedData = rsa.Encrypt(data, false);
                return encryptedData;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }

        private static byte[] SignData(byte[] dataBytes, string privateKey, ILogger logger)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(privateKey);
                var signatureBytes = rsa.SignData(dataBytes, CryptoConfig.MapNameToOID("SHA256"));
                return signatureBytes;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }
    }
}
