using System;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public static class MD5FileHasher
    {
        public static string MD5HashFile(string inputText)
        {
            try
            {
                using (MD5 md5 = MD5.Create())
                {
                    byte[] inputBytes = Encoding.ASCII.GetBytes(inputText);
                    byte[] hashBytes = md5.ComputeHash(inputBytes);

                    // return Convert.ToBase64String(hashBytes);
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < hashBytes.Length; i++)
                    {
                        sb.Append(hashBytes[i].ToString("X2"));
                    }
                    return sb.ToString();
                }
            }
            catch (System.Exception)
            {

                throw;
            }
        }
    }
}
