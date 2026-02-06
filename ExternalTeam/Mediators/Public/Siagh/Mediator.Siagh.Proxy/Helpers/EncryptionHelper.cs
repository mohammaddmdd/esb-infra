using System;
using System.IO;
using Mediator.Siagh.Proxy.Models;
using Microsoft.Extensions.Logging;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Runtime.Serialization.Formatters.Binary;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Siagh.Proxy.Helpers
{
    public class EncryptionHelper
    {
        public static MessageWithSign DecryptMessage(TransferMessage transferMessage, string privateKey, ILogger logger)
        {
            MessageWithSign messageWithSign = null;
            try
            {
                var decreptedKey = DecryptData(transferMessage, privateKey, logger);
                var aesDecryptedMessage = AesDecrypt(transferMessage.encryptedSignedMessage, decreptedKey, logger);
                messageWithSign= aesDecryptedMessage.ConvertToString().JsonDeserialize<MessageWithSign>();
                //messageWithSign = DeSerializeoByteToObject<MessageWithSign>(aesDecryptedMessage, logger);
            }
            catch (Exception)
            {
            }

            return messageWithSign;
        }

        public static bool VerifySignMessage(TransferMessage transferMessage, MessageWithSign messageWithSign, string publicKey, ILogger logger)
        {
            bool verified = false;
            try
            {
                verified = VerifySignature(transferMessage, messageWithSign, publicKey, logger);
            }
            catch (Exception)
            {
            }
            return verified;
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

        #region PrivateMethods      

        private static byte[] DecryptData(TransferMessage transferMessage, string privateKey, ILogger logger)
        {
            try
            {              
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(privateKey);
              
                var decryptedDataBytes = rsa.Decrypt(transferMessage.encryptedKey, false);
                return decryptedDataBytes;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }

        private static byte[] AesDecrypt(byte[] inputByte, byte[] key, ILogger logger)
        {
            try
            {
                using Aes aesAlg = Aes.Create();
                aesAlg.Key = key;
                aesAlg.Mode = CipherMode.ECB;
                aesAlg.Padding = PaddingMode.PKCS7;
                using ICryptoTransform decryptor = aesAlg.CreateDecryptor();
                byte[] plaintextBytes = decryptor.TransformFinalBlock(inputByte, 0, inputByte.Length);
                return plaintextBytes;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }

       
        private static bool VerifySignature(TransferMessage transferMessage, MessageWithSign messageWithSign, string publicKey, ILogger logger)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(publicKey);
                return rsa.VerifyData(messageWithSign.originalMessage, CryptoConfig.MapNameToOID("SHA256"), messageWithSign.signedMessage);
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

        #endregion
    }
}

