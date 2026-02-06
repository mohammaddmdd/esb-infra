using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public static class CryptoTextHelper
    {
        public static string EncryptText(this string text, string password)
        {
            if (string.IsNullOrEmpty(text))
                return null;

            string chipperText;
            var byteText = Encoding.Unicode.GetBytes(text);
            var salt = Encoding.ASCII.GetBytes(password.Length.ToString());
            using (var rm = Aes.Create())
            {
                using (var pdb = new PasswordDeriveBytes(password, salt))
                {
                    rm.Key = pdb.GetBytes(32);
                    rm.IV = pdb.GetBytes(16);

                    var t = rm.EncryptCbc(byteText, rm.IV);
                    chipperText = Convert.ToBase64String(t);
                }
            }
            return chipperText;
        }

        public static string DecryptText(this string chipperText, string password)
        {
            if (string.IsNullOrEmpty(chipperText))
                return null;

            string decryptoData;

            using var aes = Aes.Create();
            var encryptedData = Convert.FromBase64String(chipperText);
            var salt = Encoding.ASCII.GetBytes(password.Length.ToString());
            using var secretKey = new PasswordDeriveBytes(password, salt);
            aes.Key = secretKey.GetBytes(32);


            var plainText = aes.DecryptCbc(encryptedData, secretKey.GetBytes(16));
            decryptoData = Encoding.Unicode.GetString(plainText, 0, plainText.Length);
            return decryptoData;
        }
    }
}
