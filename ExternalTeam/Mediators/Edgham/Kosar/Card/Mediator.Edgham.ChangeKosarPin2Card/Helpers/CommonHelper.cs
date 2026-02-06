using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Edgham.ChangeKosarPin2Card.Helpers
{
    public static class CommonHelper
    {
        #region Common
        private static byte[] HexToBytes(string hexStr)
        {
            return Enumerable
                 .Range(0, hexStr.Length)
                 .Where(x => x % 2 == 0)
                 .Select(s => Convert.ToByte(hexStr.Substring(s, 2), 16))
                 .ToArray();
        }

        private static string BytesToHex(byte[] bytes)
        {
            StringBuilder hex = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }

        private static byte[] CreateRandomByteArray(int length)
        {
            byte[] random = new byte[length];
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            rng.GetBytes(random);
            return random;
        }

        #endregion

        #region PinBlockFormat0

        private static string CalculatePin(byte[] pinBlock, string cardBlock, ILogger logger)
        {
            try
            {
                // get Block 2
                var block2 = $"0000{cardBlock}";
                var block2ByteArray = HexToBytes(block2);

                // get Block 1
                for (var i = 0; i < block2ByteArray.Length; i++)
                    pinBlock[i] ^= block2ByteArray[i];

                var pinLength = Math.Abs(pinBlock[0]);
                if (pinLength > 12)
                    throw new MediatorException("PIN Block Error", 811, new List<ErrorItem> { new ErrorItem() { Code = 1114, ParamName = "Pin", ParamPath = "Pin" } });

                // get pin
                var pinBlockHexString = BitConverter.ToString(pinBlock).Replace("-", "");
                var pin = pinBlockHexString.Substring(2, pinLength)?.ToUpper();
                var pad = pinBlockHexString.Substring(pinLength + 2, (pinBlockHexString.Length - 1) - (pinLength + 2));

                if (pad.Any(p => !p.Equals('F')))
                    throw new MediatorException("PIN Block Error", 811, new List<ErrorItem> { new ErrorItem() { Code = 1194, ParamName = "Pad", ParamPath = "Pad" } });

                return pin;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Decryption", 0);
            }
        }

        public static string DecryptPin(string cipherPin, string pan, string key, ILogger logger)
        {
            var chipperBytes = HexToBytes(cipherPin);
            var keyBytes = HexToBytes(key);
            var ivBytes = new byte[8];
            var inputPanPinBlock = Regex.Match(pan, @"(?<=\d{3}).*(?=\d{1})").Value;

            var pinBlockBytes = TripleDesCryptoDecryptor(chipperBytes, keyBytes, ivBytes, PaddingMode.None, logger);
            var pin = CalculatePin(pinBlockBytes, inputPanPinBlock, logger);

            return pin;
        }

        #endregion

        #region SwitchCvv2Encryption

        private static byte[] CreateCVV2Block(string cvv2, ILogger logger)
        {
            try
            {
                var randomBlock = CreateRandomByteArray(12);
                cvv2 = cvv2.PadRight(4, ' ');
                var cvv2Bytes = cvv2.ConvertToBytes();
                return cvv2Bytes.Concat(randomBlock).ToArray();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Encryption", 0);
            }
        }

        public static string EncryptCvv2(string cvv2, string key, ILogger logger)
        {
            var bytesKey = HexToBytes(key);
            var cvv2Block = CreateCVV2Block(cvv2, logger);
            var cipherCvv2 = TripleDesCryptoEncryptor(cvv2Block, bytesKey, new byte[8], PaddingMode.None, logger);
            var cipherHex = BytesToHex(cipherCvv2);
            return cipherHex;
        }

        //public static string DecryptCvv2(string hexCvv2, string key, ILogger logger)
        //{
        //    var bytesKey = HexToBytes(key);
        //    var cipherBytes = HexToBytes(hexCvv2);
        //    var plainBytes = TripleDesCryptoDecryptor(cipherBytes, bytesKey, new byte[8], PaddingMode.None, logger);
        //    var plainCvv2 = plainBytes.ConvertToString().Substring(0, 4).Trim();
        //    return plainCvv2;
        //}

        #endregion

        #region TripleDESEncryption

        private static byte[] TripleDesCryptoDecryptor(byte[] chipperBytes, byte[] keyBytes, byte[] ivBytes, PaddingMode padding, ILogger logger)
        {
            try
            {
                using (var tripleDesCrypto = new TripleDESCryptoServiceProvider { Padding = padding })
                {
                    using (var memStream = new MemoryStream(chipperBytes))
                    {
                        using (var cryptoStream = new CryptoStream(memStream, tripleDesCrypto.CreateDecryptor(keyBytes, ivBytes), CryptoStreamMode.Read))
                        {
                            cryptoStream.Read(chipperBytes, 0, chipperBytes.Length);
                            cryptoStream.FlushFinalBlock();
                            return memStream.ToArray();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Decryption", 0);
            }
        }

        private static byte[] TripleDesCryptoEncryptor(byte[] plainBytes, byte[] Key, byte[] IV, PaddingMode padding, ILogger logger)
        {
            try
            {
                using (var tdes = new TripleDESCryptoServiceProvider() { Padding = padding })
                {
                    ICryptoTransform encryptor = tdes.CreateEncryptor(Key, IV);
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            cs.Write(plainBytes, 0, plainBytes.Length);
                            cs.FlushFinalBlock();
                            return ms.ToArray();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Encryption", 0);
            }
        }

        #endregion

        #region RSAEncryption
        internal static string RSAEncryptPin(ServiceBus.ApiGateway.Core.Business.MessageQueue.DispatcherMessage dispatcherMessage, string pin, ILogger logger)
        {
            try
            {
                string kosarRsaPublicKey = "KosarRsaPublicKey";
                byte[] cipherBytes;
                var byteData = Encoding.UTF8.GetBytes(pin);

                var publicKey = dispatcherMessage.ApiOptions[kosarRsaPublicKey];

                using (var rsaCryptoServiceProvider = new RSACryptoServiceProvider())
                {
                    rsaCryptoServiceProvider.FromXmlString(publicKey);
                    cipherBytes = rsaCryptoServiceProvider.Encrypt(byteData, false);
                    return Convert.ToBase64String(cipherBytes);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in Encryption", 0);
            }
        }
        #endregion
    }
}
