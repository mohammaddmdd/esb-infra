using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Psp.ShopPinInquiry
{
    public static class CommonHelper
    {
        public static string DecryptInputResponseParam(string chipperText, string key, ILogger logger)
        {
            try
            {
                if (string.IsNullOrEmpty(chipperText))
                    return null;

                string decryptData;
                var byteKey = new byte[16];
                using (var sha1 = SHA1.Create())
                    Array.Copy(sha1.ComputeHash(key.ConvertToBytes()), byteKey, 16);

                var chipperByte = Convert.FromBase64String(chipperText);
                using (var rm = new AesCryptoServiceProvider { Key = byteKey, Mode = CipherMode.ECB })
                using (var decrypt = rm.CreateDecryptor())
                    decryptData = decrypt.TransformFinalBlock(chipperByte, 0, chipperByte.Length).ConvertToString();
                return decryptData;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex.Message, ex);
                throw new MediatorException("invalidToken", 1038, new CustomList<ErrorItem> { new ErrorItem { Code = 1194, ParamPath = "Token", ParamName = "Token" } });
            }
        }

        public static string EncryptOutputResponseParam(string plainText, string key, ILogger logger)
        {
            try
            {
                if (string.IsNullOrEmpty(plainText))
                    return null;

                byte[] cipherBytes;
                var byteData = plainText.ConvertToBytes();
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(key);
                    cipherBytes = rsa.Encrypt(byteData, false);
                }
                return Convert.ToBase64String(cipherBytes);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex.Message, ex);
                throw;
            }
        }

        public static string CalculateOutputResponseCode(string chipperText, string inputKey, string outputKey, ILogger logger)
        {
            var plainText = DecryptInputResponseParam(chipperText, inputKey, logger);
            var encryptText = EncryptOutputResponseParam(plainText, outputKey, logger);
            return encryptText;
        }
    }
}
