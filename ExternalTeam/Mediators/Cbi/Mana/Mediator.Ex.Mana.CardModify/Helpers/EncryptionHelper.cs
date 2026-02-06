using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.OpenSsl;
using System.Collections.Generic;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Encodings;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Mana.CardModify.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Mana.CardModify.Shares.Enums;

namespace Mediator.Ex.Mana.CardModify.Helpers
{
    public class EncryptionHelper
    {
        #region AES

        public static DigitalEnvelope EncryptAes(byte[] dataToEncrypt, string pemRsaPublicKey, ILogger logger)
        {
            try
            {
                var key = CreateRandomKeyByteArray(16);
                var iv = CreateRandomKeyByteArray(16);

                using var aes = new AesCryptoServiceProvider { Key = key, IV = iv, Padding = PaddingMode.PKCS7 };
                using var memoryStream = new MemoryStream();
                using var cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
                cryptoStream.Write(dataToEncrypt, 0, dataToEncrypt.Length);
                cryptoStream.FlushFinalBlock();

                return new DigitalEnvelope()
                {
                    EncryptedKey = ByteArrayToHex(EncryptRsa(key, pemRsaPublicKey, logger)),
                    IV = ByteArrayToHex(iv),
                    EncryptedData = ByteArrayToHex(memoryStream.ToArray())
                };
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("EncryptAesExc", (int)RsCodeType.ErrorEncryptData);
            }
        }

        public static string DecryptAes(DigitalEnvelope envelope, string pemRsaPrivateKey, ILogger logger)
        {
            try
            {
                var data = HexToByteArray(envelope.EncryptedData);
                var iv = HexToByteArray(envelope.IV);
                var key = HexToByteArray(envelope.EncryptedKey);
                var decKey = DecryptRsa(key, pemRsaPrivateKey, logger);

                using var aes = new AesCryptoServiceProvider { Key = decKey, IV = iv };
                using var memoryStream = new MemoryStream();
                using var cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write);
                cryptoStream.Write(data, 0, data.Length);
                cryptoStream.FlushFinalBlock();
                return memoryStream.ToArray().ConvertToString();
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("DecryptAesExc", (int)RsCodeType.ErrorDecryptData);
            }
        }

        #endregion

        #region RSA

        static public byte[] DecryptRsa(byte[] DataToDecrypt, string pemRsaPrivateKey, ILogger logger)
        {
            try
            {
                const string KEY_HEADER = "-----BEGIN RSA PRIVATE KEY-----\n";
                const string KEY_FOOTER = "\n-----END RSA PRIVATE KEY-----";

                var decryptor = CreateOaepEncoding(pemRsaPrivateKey, KEY_HEADER, KEY_FOOTER, out PemReader pemReader);
                var rsaPub = (AsymmetricCipherKeyPair)pemReader.ReadObject();
                decryptor.Init(false, rsaPub.Private);
                var plain = decryptor.ProcessBlock(DataToDecrypt, 0, DataToDecrypt.Length);
                return plain;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("DecryptRsaExc", (int)RsCodeType.ErrorDecryptData);
            }
        }

        static public byte[] EncryptRsa(byte[] DataToEncrypt, string pemRsaPublicKey, ILogger logger)
        {
            try
            {
                const string KEY_HEADER = "-----BEGIN PUBLIC KEY-----\n";
                const string KEY_FOOTER = "\n-----END PUBLIC KEY-----";

                var encryptor = CreateOaepEncoding(pemRsaPublicKey, KEY_HEADER, KEY_FOOTER, out PemReader pemReader);
                var rsaPub = (AsymmetricKeyParameter)pemReader.ReadObject();
                encryptor.Init(true, rsaPub);
                var cipher = encryptor.ProcessBlock(DataToEncrypt, 0, DataToEncrypt.Length);
                return cipher;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("EncryptRsaExc", (int)RsCodeType.ErrorEncryptData);
            }
        }        

        #endregion

        #region PrivateMethods

        private static List<string> SplitByLength(string str, int maxLength)
        {
            int index = 0;
            var strArray = new List<string>();
            while (index + maxLength < str.Length)
            {
                strArray.Add(str.Substring(index, maxLength));
                index += maxLength;
            }
            strArray.Add(str.Substring(index));
            return strArray;
        }

        public static byte[] HexToByteArray(string hex)
        {
            hex = hex.Replace("-", "");
            var raw = new byte[hex.Length / 2];
            for (var i = 0; i < raw.Length; i++)
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return raw;
        }

        private static byte[] CreateRandomKeyByteArray(int length)
        {
            using var randomNumberGenerator = new RNGCryptoServiceProvider();
            var randomNumber = new byte[length];
            randomNumberGenerator.GetBytes(randomNumber);
            return randomNumber;
        }

        public static string ByteArrayToHex(byte[] bytes)
        {
            var hexString = new StringBuilder(bytes.Length * 2);
            foreach (var item in bytes)
                hexString.Append(item.ToString("X2"));

            return hexString.ToString().ToUpper();
        }

        private static OaepEncoding CreateOaepEncoding(string pemRsaPublicKey, string KEY_HEADER, string KEY_FOOTER, out PemReader pemReader)
        {
            var tr = new StringReader(KEY_HEADER + string.Join("\n", SplitByLength(pemRsaPublicKey, 64)) + KEY_FOOTER);
            pemReader = new PemReader(tr);
            return new OaepEncoding(new RsaEngine(), new Sha256Digest(), new Sha1Digest(), null);
        }

        #endregion
    }
}
