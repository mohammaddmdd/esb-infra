using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Text;


namespace Mediator.Edgham.ChangeGhavaminPin2Card.Helpers
{
    public static class CommonHelper
    {
        /// <summary>
        /// this method decrypting by PIN Block format 0
        /// </summary>
        /// <param name="cipherPin">pin number</param>
        /// <param name="pan">card number</param>
        /// <param name="key">key</param>
        /// <returns></returns>
        public static string PinBlockDecrypting(string cipherPin, string pan, string key, ILogger logger)
        {
            var chipperBytes = HexToBytes(cipherPin);
            var keyBytes = HexToBytes(key);
            var ivBytes = new byte[8];
            var inputPanPinBlock = Regex.Match(pan, @"(?<=\d{3}).*(?=\d{1})").Value;

            var pinBlockBytes = TripleDesCryptoDecryptor(chipperBytes, keyBytes, ivBytes, PaddingMode.None, logger);
            var pin = CalculatePin(pinBlockBytes, inputPanPinBlock, logger);

            return pin;
        }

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

        private static byte[] CreateCvv2Block(string cvv2, ILogger logger)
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
            var cvv2Block = CreateCvv2Block(cvv2, logger);
            var cipherCvv2 = TripleDesCryptoEncryptor(cvv2Block, bytesKey, new byte[8], PaddingMode.None, logger);
            var cipherHex = BytesToHex(cipherCvv2);
            return cipherHex;
        }

        #endregion

        #region TripleDESEncryption/Decryption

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

        private static byte[] TripleDesCryptoDecryptor(byte[] chipperBytes, byte[] keyBytes, byte[] ivBytes, PaddingMode padding, ILogger logger)
        {
            try
            {
                using (var tripleDesCrypto = new TripleDESCryptoServiceProvider { Padding = padding })
                {
                    using (var memStream = new MemoryStream(chipperBytes))
                    {
                        using (var cryptoStream = new CryptoStream(memStream,
                            tripleDesCrypto.CreateDecryptor(keyBytes, ivBytes), CryptoStreamMode.Read))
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

        #endregion

        #region RSAEncryption
        internal static string RsaEncryption(string pin, string key, ILogger logger)
        {
            try
            {
                byte[] cipherBytes;
                var byteData = pin.ConvertToBytes();

                using (var rsaCryptoServiceProvider = new RSACryptoServiceProvider())
                {
                    rsaCryptoServiceProvider.FromXmlString(key);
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
