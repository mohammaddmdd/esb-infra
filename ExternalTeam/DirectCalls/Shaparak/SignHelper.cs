using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Shaparak
{
    public static class SignHelper
    {
        public static byte[] SignSha256(byte[] data, string body)
        {
            try
            {
                var privateKey = string.Empty;
                byte[] signData;
                using (var rsa = new RSACryptoServiceProvider(2048))
                {
                    rsa.FromXmlString(body);
                    signData = rsa.SignData(data, CryptoConfig.MapNameToOID("SHA256"));
                }
                return signData;
            }
            catch (Exception ex)
            {              
            }
            return null;
        }

        public static byte[] ConvertToBytes(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }

        public static string GetExceptionDetails(this Exception exception)
        {
            PropertyInfo[] properties = exception.GetType()
                                    .GetProperties();
            List<string> fields = new List<string>();
            foreach (PropertyInfo property in properties)
            {
                object value = property.GetValue(exception, null);
                fields.Add(String.Format(
                                 "{0} = {1}",
                                 property.Name,
                                 value != null ? value.ToString() : String.Empty
                ));
            }
            return String.Join("\n", fields.ToArray());
        }
    }
}
