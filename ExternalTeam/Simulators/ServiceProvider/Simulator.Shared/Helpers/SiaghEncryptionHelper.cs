using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using Simulator.Shared.Extensions;
using Simulator.Shared.Models.EncryptionModels;

namespace Simulator.Shared.Helpers
{
    public class SiaghEncryptionHelper
    {
        public static MessageWithSign DecryptMessage(TransferMessage transferMessage, string privateKey)
        {
            try
            {
                var decreptedKey = DecryptData(transferMessage, privateKey);
                var aesDecryptedMessage = AesDecrypt(transferMessage.EncryptedSignedMessage, decreptedKey);
                return aesDecryptedMessage.ConvertToString().Deserialize<MessageWithSign>();
                //messageWithSign = DeSerializeoByteToObject<MessageWithSign>(aesDecryptedMessage, logger);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public static bool VerifySignMessage(TransferMessage transferMessage, MessageWithSign messageWithSign, string publicKey)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(publicKey);
                return rsa.VerifyData(messageWithSign.OriginalMessage, CryptoConfig.MapNameToOID("SHA256"), messageWithSign.SignedMessage);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static TransferMessageForEncrypt EncryptMessage(MessageWithSign messageWithSign, string publicKey)
        {
            //var myMessageBytes = SerializeObjectToByte(messageWithSign);
            var myMessageBytes = messageWithSign.ToJson().ConvertToBytes();
            var aesKey = GetAesKey();
            var aesEncryptedMessage = AesEncrypt(myMessageBytes, aesKey);
            var encrptedKey = EncryptData(aesKey, publicKey);
            var transferMessage = TransferMessageForEncrypt.Set(encrptedKey, aesEncryptedMessage);
            return transferMessage;
        }

        public static MessageWithSign SignMessage(string originalMessage, string privateKey)
        {
            try
            {
                var originalMessageBytes = Encoding.UTF8.GetBytes(originalMessage);
                var singedMessage = SignData(originalMessageBytes, privateKey);
                var messageWithSign = MessageWithSign.Set(originalMessageBytes, singedMessage);
                return messageWithSign;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region PrivateMethods      

        private static byte[] DecryptData(TransferMessage transferMessage, string privateKey)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(privateKey);
                var decryptedDataBytes = rsa.Decrypt(transferMessage.EncryptedKey, false);
                return decryptedDataBytes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static byte[] AesDecrypt(byte[] inputByte, byte[] key)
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
            catch (Exception)
            {
                throw;
            }
        }

        //private static object DeSerializeoByteToObject(byte[] bytes)
        //{
        //    try
        //    {
        //        using var ms = new MemoryStream(bytes);
        //        var formatter = new BinaryFormatter();
        //        formatter.Binder = new MessageWithSignBinder();
        //        return formatter.Deserialize(ms);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        private static bool VerifySignature(TransferMessage transferMessage, MessageWithSign messageWithSign, string publicKey)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(publicKey);
                return rsa.VerifyData(messageWithSign.OriginalMessage, CryptoConfig.MapNameToOID("SHA256"), messageWithSign.SignedMessage);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static byte[] SignData(byte[] dataBytes, string privateKey)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(privateKey);
                var signatureBytes = rsa.SignData(dataBytes, CryptoConfig.MapNameToOID("SHA256"));
                return signatureBytes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        //private static byte[] SerializeObjectToByte(object obj)
        //{
        //    try
        //    {
        //        var formatter = new BinaryFormatter();
        //        using var ms = new MemoryStream();
        //        formatter.Serialize(ms, obj);
        //        byte[] bytes = ms.ToArray();
        //        return bytes;

        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        private static byte[] GetAesKey(int keySize = 32)
        {
            try
            {
                var keyBytes = new byte[keySize];
                using var rng = new RNGCryptoServiceProvider();
                rng.GetBytes(keyBytes);
                return keyBytes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private static byte[] AesEncrypt(byte[] inputByte, byte[] key)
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
            catch (Exception)
            {
                throw;
            }
        }

        private static byte[] EncryptData(byte[] data, string publicKey)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(publicKey);
                byte[] encryptedData = rsa.Encrypt(data, false);
                return encryptedData;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }

}
