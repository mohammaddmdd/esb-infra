using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Text;

namespace Mediator.Edgham.ChangeKosarPin1Card.Helpers
{
    public static class CommonHelper
    {
        internal static string RsaEncryption(ServiceBus.ApiGateway.Core.Business.MessageQueue.DispatcherMessage dispatcherMessage, string pin, ILogger logger)
        {
            try
            {
                byte[] cipherBytes;
                var byteData = Encoding.UTF8.GetBytes(pin);

                var publicKey = dispatcherMessage.ApiOptions[KosarConst.KosarRsaPublicKey];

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

        #region Private methods

        private static byte[] HexToBytes(string hexStr)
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
                        new List<ErrorItem> {new ErrorItem {Code = 1114, ParamName = "Pin", ParamPath = "Pin"}});

                // get pin
                var pinBlockHexString = BitConverter.ToString(pinBlock).Replace("-", "");
                var pin = pinBlockHexString.Substring(2, pinLength)?.ToUpper();
                var pad = pinBlockHexString.Substring(pinLength + 2, (pinBlockHexString.Length - 1) - (pinLength + 2));

                if (pad.Any(p => !p.Equals('F')))
                    throw new MediatorException("PIN Block Error", 811,
                        new List<ErrorItem> {new ErrorItem() {Code = 1194, ParamName = "Pad", ParamPath = "Pad"}});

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

        private static byte[] TripleDesCryptoDecryptor(byte[] chipperBytes, byte[] keyBytes, byte[] ivBytes,
            PaddingMode padding, ILogger logger)
        {
            try
            {
                using (var tripleDesCrypto = new TripleDESCryptoServiceProvider {Padding = padding})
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
    }
}