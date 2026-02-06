using Mediator.Ex.Mana.CardInquiry.Models.SubModels;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.OpenSsl;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Helpers
{
    public class EncryptionHelper
    {
        #region AES

        public static DigitalEnvelopeTest EncryptAes(byte[] dataToEncrypt, string pemRsaPublicKey, ILogger logger)
        {
            try
            {
                var key = CreateRandomKeyByteArray(16);
                var iv = CreateRandomKeyByteArray(16);

                using AesCryptoServiceProvider aes = new AesCryptoServiceProvider { Key = key, IV = iv, Padding = PaddingMode.PKCS7 };
                using MemoryStream memoryStream = new MemoryStream();
                using CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
                cryptoStream.Write(dataToEncrypt, 0, dataToEncrypt.Length);
                cryptoStream.FlushFinalBlock();

                return new DigitalEnvelopeTest()
                {
                    EncryptedKey = ByteArrayToHex(EncryptRsa(key, pemRsaPublicKey, logger)),
                    IV = ByteArrayToHex(iv),
                    EncryptedData = ByteArrayToHex(memoryStream.ToArray())
                };
            }
            catch (Exception ex)
            {
                throw new MediatorException("EncryptAesExc", 0);
            }
        }

        public static string DecryptAes(DigitalEnvelopeTest envelope, string pemRsaPrivateKey, ILogger logger)
        {
            try
            {
                var data = HexToByteArray(envelope.EncryptedData);
                var iv = HexToByteArray(envelope.IV);
                var key = HexToByteArray(envelope.EncryptedKey);
                var decKey = DecryptRsa(key, pemRsaPrivateKey, logger);

                using AesCryptoServiceProvider aes = new AesCryptoServiceProvider { Key = decKey, IV = iv };
                using MemoryStream memoryStream = new MemoryStream();
                using CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write);
                cryptoStream.Write(data, 0, data.Length);
                cryptoStream.FlushFinalBlock();
                return memoryStream.ToArray().ConvertToString();
            }
            catch (Exception ex)
            {
                throw new MediatorException("DecryptAesExc", 0);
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

                using var tr = new StringReader(KEY_HEADER + string.Join("\n", SplitByLength(pemRsaPrivateKey, 64)) + KEY_FOOTER);

                var pemReader = new PemReader(tr);
                var rsaPub = (AsymmetricCipherKeyPair)pemReader.ReadObject();
                var decryptor = new OaepEncoding(new RsaEngine(), new Sha256Digest(), new Sha1Digest(), null);
                decryptor.Init(false, rsaPub.Private);
                var plain = decryptor.ProcessBlock(DataToDecrypt, 0, DataToDecrypt.Length);
                return plain;
            }
            catch (Exception ex)
            {
                throw new MediatorException("DecryptRsaExc", 0);
            }
        }

        static public byte[] EncryptRsa(byte[] DataToEncrypt, string pemRsaPublicKey, ILogger logger)
        {
            try
            {
                const string KEY_HEADER = "-----BEGIN PUBLIC KEY-----\n";
                const string KEY_FOOTER = "\n-----END PUBLIC KEY-----";

                using var tr = new StringReader(KEY_HEADER + string.Join("\n", SplitByLength(pemRsaPublicKey, 64)) + KEY_FOOTER);
                var pemReader = new PemReader(tr);
                var rsaPub = (AsymmetricKeyParameter)pemReader.ReadObject();
                var encryptor = new OaepEncoding(new RsaEngine(), new Sha256Digest(), new Sha1Digest(), null);
                encryptor.Init(true, rsaPub);
                var cipher = encryptor.ProcessBlock(DataToEncrypt, 0, DataToEncrypt.Length);
                return cipher;
            }
            catch (Exception ex)
            {
                throw new MediatorException("EncryptRsaExc", 0);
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

        #endregion
    }
}
