using SiaghSignApp.Models;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;

namespace SiaghSignApp.CommonHelper
{
    public class EncryptionHelper
    {
        public static MessageWithSign DecryptMessage(TransferMessage transferMessage, string privateKey)
        {
            MessageWithSign messageWithSign = null;
            try
            {
                var decreptedKey = DecryptData(transferMessage, privateKey);
                var aesDecryptedMessage = AesDecrypt(transferMessage.EncryptedSignedMessage, decreptedKey);
                messageWithSign = (MessageWithSign)DeSerializeoByteToObject(aesDecryptedMessage);
            }
            catch (Exception ex)
            {
            }

            return messageWithSign;
        }

        public static bool VerifySignMessage(TransferMessage transferMessage, MessageWithSign messageWithSign, string publicKey)
        {
            bool verified = false;
            try
            {
                verified = VerifySignature(transferMessage, messageWithSign, publicKey);
            }
            catch (Exception ex)
            {
            }
            return verified;
        }

        public static TransferMessageForEncrypt EncryptMessage(MessageWithSign messageWithSign, string publicKey)
        {
            var myMessageBytes = SerializeObjectToByte(messageWithSign);
            var aesKey = GetAesKey();
            var aesEncryptedMessage = AesEncrypt(myMessageBytes, aesKey);
            var encrptedKey = EncryptData(aesKey, publicKey);
            var transferMessage = TransferMessageForEncrypt.Set(encrptedKey, aesEncryptedMessage);
            //var transferMessage = TransferMessage.Set(encrptedKey, aesEncryptedMessage);
            return transferMessage;
        }

        public static MessageWithSign SignMessage(string originalMessage, string privateKey)
        {
            MessageWithSign messageWithSign = null;
            try
            {
                var originalMessageBytes = Encoding.UTF8.GetBytes(originalMessage);
                var singedMessage = SignData(originalMessageBytes, privateKey);
                messageWithSign = MessageWithSign.Set(originalMessageBytes, singedMessage);
            }
            catch (Exception)
            {
            }

            return messageWithSign;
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
            catch (Exception ex)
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
            catch (Exception ex)
            {
                throw;
            }
        }

        private static object DeSerializeoByteToObject(byte[] bytes)
        {
            try
            {
                using var ms = new MemoryStream(bytes);
                var formatter = new BinaryFormatter();
                formatter.Binder = new MessageWithSignBinder();
                return formatter.Deserialize(ms);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private static bool VerifySignature(TransferMessage transferMessage, MessageWithSign messageWithSign, string publicKey)
        {
            try
            {
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(publicKey);
                return rsa.VerifyData(messageWithSign.originalMessage, CryptoConfig.MapNameToOID("SHA256"), messageWithSign.signedMessage);
            }
            catch (Exception ex)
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
            catch (Exception ex)
            {                
                throw;
            }
        }

        private static byte[] SerializeObjectToByte(object obj)
        {
            try
            {
                var formatter = new BinaryFormatter();
                using var ms = new MemoryStream();
                formatter.Serialize(ms, obj);
                byte[] bytes = ms.ToArray();
                return bytes;
            }
            catch (Exception ex)
            {                
                throw;
            }
        }     

        private static byte[] GetAesKey(int keySize = 32)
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
            catch (Exception ex)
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
            catch (Exception ex)
            {                
                throw;
            }
        }

        #endregion
    }
}
