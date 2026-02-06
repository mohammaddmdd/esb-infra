using System;
using System.Security.Cryptography;
using System.Text;

namespace Fanap.IPG.Common
{
    public class SecurityHelper
    {
        public static string CreateSignature(string data, string privateKey)
        {
            RSACryptoServiceProvider csp = new RSACryptoServiceProvider();
            csp.FromXmlString(privateKey);

            byte[] inputBytes = Encoding.UTF8.GetBytes(data);
            byte[] signatureBytes = csp.SignData(inputBytes, "SHA1");
            return Convert.ToBase64String(signatureBytes);
        }

        public static byte[] ToSha1(string input)
        {
            SHA1 sha1 = new SHA1Managed();
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            return sha1.ComputeHash(inputBytes);
        }

        public static string ToSha1String(string input)
        {
            return Convert.ToBase64String(ToSha1(input));
        }
      
        public static string DecryptRSA(byte[] encryptdata, string privateKeyAsXmlString)
        {
            byte[] encryptDataToByte = encryptdata;
            using (RSACryptoServiceProvider rsaCryptoServiceProvider = new RSACryptoServiceProvider())
            {
                rsaCryptoServiceProvider.FromXmlString(privateKeyAsXmlString);
                byte[] decryptedBytes = rsaCryptoServiceProvider.Decrypt(encryptDataToByte, false);
                return UnicodeEncoding.UTF8.GetString(decryptedBytes);
            }
        }

        public static string EncryptRSA(string plainTxt, string privateKeyAsXmlString)
        {
            byte[] decryptDataToByte = Encoding.UTF8.GetBytes(plainTxt);
            decryptDataToByte = decryptDataToByte;
            using (RSACryptoServiceProvider rsaCryptoServiceProvider = new RSACryptoServiceProvider())
            {
                rsaCryptoServiceProvider.FromXmlString(privateKeyAsXmlString);
                byte[] encryptedBytes = rsaCryptoServiceProvider.Encrypt(decryptDataToByte, false);
                return Convert.ToBase64String(encryptedBytes);
            }
        }
        
    }
}
