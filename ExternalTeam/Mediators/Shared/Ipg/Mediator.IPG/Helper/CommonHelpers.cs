using System;
using System.IO;
using System.Linq;
using System.Text;
using Mediator.IPG.Shareds;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.IPG.Helper
{
    public static class CommonHelpers
    {
        public static List<ErrorItemWithValue> GetErrorList(int rsCodeType, string propertyName, object propertyValue)
        {
            return new List<ErrorItemWithValue>{ new ErrorItemWithValue
            {
                Code = rsCodeType,
                ParamName = propertyName,
                ParamPath = propertyName,
                Values = new List<object> { propertyValue }
            }
            };
        }

        public static ErrorItemWithValue GetErrorItem(int rsCodeType, string propertyName, object propertyValue)
        {
            return new ErrorItemWithValue
            {
                Code = rsCodeType,
                ParamName = propertyName,
                ParamPath = propertyName,
                Values = new List<object> { propertyValue }
            };
        }

        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName, bool apiOptionsWithTryGet = false)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (apiOptionsWithTryGet)
            {
                if (dispatcherMessage.ApiOptions.TryGetValue(configName, out configValue) && !string.IsNullOrWhiteSpace(configValue))
                    return configValue;
                else
                    return configValue;
            }
            else
                return dispatcherMessage.ApiOptions[configName];
        }

        //public static string GetPrivateKey(string keyContainerName, ILogger logger)
        //{
        //    try
        //    {
        //        string privateKey;
        //        var cs = new CspParameters { KeyContainerName = keyContainerName };
        //        using (var rsa = new RSACryptoServiceProvider(cs))
        //            privateKey = rsa.ToXmlString(true);
        //        return privateKey;
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.MediatorInFlowCatch(ex.Message, ex);
        //        throw new MediatorException("ErrorGetPrivateKey", (int)RsCodeType.Unknown);
        //    }
        //}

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
                throw new MediatorException("ErrorHashSha256", (int)RsCodeType.Unknown);
            }
        }

        public static string MaskCardNumber(string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }

        public static string ReplaceInvalidCharsInDescWithWhiteSpace(this string input, string invalidCharsInDesc)
        {
            string result;
            try
            {
                if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(invalidCharsInDesc))
                    return input;

                var pattern = "[" + invalidCharsInDesc + "]";
                var replacement = "";
                var rgx = new Regex(pattern);
                result = rgx.Replace(input, replacement);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
                result = input;
            }
            return result;
        }

        /// <summary>
        /// this method decrypting by PIN Block format 0
        /// </summary>
        /// <param name="cipherPin">pin number</param>
        /// <param name="pan">card number</param>
        /// <param name="key">key</param>
        /// <returns></returns>
        public static string PinBlockDecrypting(string cipherPin, string cardNum, string key, ILogger logger)
        {
            var chipperBytes = HexToBytes(cipherPin);
            var keyBytes = HexToBytes(key);
            var ivBytes = new byte[8];
            var inputPanPinBlock = Regex.Match(cardNum, @"(?<=\d{3}).*(?=\d{1})").Value;

            var pinBlockBytes = TripleDesCryptoDecryptor(chipperBytes, keyBytes, ivBytes, PaddingMode.None, logger);
            var pin = CalculatePin(pinBlockBytes, inputPanPinBlock, logger);

            return pin;
        }

        #region Private methods

        public static byte[] HexToBytes(string hexStr)
        {
            return Enumerable
                .Range(0, hexStr.Length)
                .Where(x => x % 2 == 0)
                .Select(s => Convert.ToByte(hexStr.Substring(s, 2), 16))
                .ToArray();
        }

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
                    throw new MediatorException("PIN Block Error", 811,
                        new List<ErrorItem> { new ErrorItem { Code = 1114, ParamName = "Pin", ParamPath = "Pin" } });

                // get pin
                var pinBlockHexString = BitConverter.ToString(pinBlock).Replace("-", "");
                var pin = pinBlockHexString.Substring(2, pinLength)?.ToUpper();
                var pad = pinBlockHexString.Substring(pinLength + 2, (pinBlockHexString.Length - 1) - (pinLength + 2));

                if (pad.Any(p => !p.Equals('F')))
                    throw new MediatorException("PIN Block Error", 811,
                        new List<ErrorItem> { new ErrorItem() { Code = 1194, ParamName = "Pad", ParamPath = "Pad" } });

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

        public static byte[] TripleDesCryptoDecryptor(byte[] chipperBytes, byte[] keyBytes, byte[] ivBytes, PaddingMode padding, ILogger logger)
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
        public static string DecryptData(string data, string key, ILogger logger)
        {
            try
            {
                string decryptedData;
                var chipperBytes = HexToBytes(data);
                var keyBytes = HexToBytes(key);
                var ivBytes = new byte[8];

                using (TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider())
                {
                    decryptedData = CommonHelpers.DecryptTripleDes(chipperBytes, keyBytes, ivBytes);
                }
                return decryptedData;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Error in TripleDesDecryption", 0);
            }
        }
        private static byte[] EncryptTripleDes(string plainText, byte[] Key, byte[] IV)
        {
            byte[] encrypted;
            // Create a new TripleDESCryptoServiceProvider.  
            using (TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider())
            {
                tdes.Mode = System.Security.Cryptography.CipherMode.ECB;
                tdes.Padding = PaddingMode.Zeros;
                // Create encryptor  
                ICryptoTransform encryptor = tdes.CreateEncryptor(Key, IV);
                // Create MemoryStream  
                using (MemoryStream ms = new MemoryStream())
                {
                    // Create crypto stream using the CryptoStream class. This class is the key to encryption  
                    // and encrypts and decrypts data from any given stream. In this case, we will pass a memory stream  
                    // to encrypt  
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        // Create StreamWriter and write data to a stream  
                        using (StreamWriter sw = new StreamWriter(cs))
                            sw.Write(plainText);
                        encrypted = ms.ToArray();
                    }
                }
            }
            // Return encrypted data  
            return encrypted;
        }
        private static string DecryptTripleDes(byte[] cipherText, byte[] Key, byte[] IV)
        {
            string plaintext = null;
            // Create TripleDESCryptoServiceProvider  
            using (TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider())
            {
                tdes.Mode = System.Security.Cryptography.CipherMode.ECB;
                tdes.Padding = PaddingMode.Zeros;
                // Create a decryptor  
                ICryptoTransform decryptor = tdes.CreateDecryptor(Key, IV);
                // Create the streams used for decryption.  
                using (MemoryStream ms = new MemoryStream(cipherText))
                {
                    // Create crypto stream  
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        // Read crypto stream  
                        using (StreamReader reader = new StreamReader(cs))
                            plaintext = reader.ReadToEnd();
                    }
                }
            }
            return plaintext;
        }
        #endregion
    }
}
