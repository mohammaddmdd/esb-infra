using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business
{

    public static class Cryptography
    {
        public static string ToSHA1(string src)
        {
            string dest = ByteArrayToHexString(ToSHA1Main(src));
            return dest;
        }

        public static byte[] ToSHA1Main(string src)
        {
            byte[] data = Encoding.UTF8.GetBytes(src);
            var encoder = new SHA1CryptoServiceProvider();
            byte[] result = encoder.ComputeHash(data);
            return result;
        }

        public static string ByteArrayToHexString(byte[] hashArray)
        {
            string hash = "";
            char t;
            int major, minor;
            for (int i = 0; i < hashArray.Length; i++)
            {
                major = hashArray[i] / 16;
                minor = hashArray[i] % 16;
                if (major >= 10) { t = (char)('A' + (major - 10)); }
                else { t = (char)('0' + (major)); }
                hash += t;
                if (minor >= 10) { t = (char)('A' + (minor - 10)); }
                else { t = (char)('0' + (minor)); }
                hash += t;
            }
            return hash;
        }

        public static byte[] HexStringToByteArray(string hexString)
        {
            if (hexString.Length % 2 != 0)
                throw new ArgumentException("Invalid lenth of hex string");

            byte[] hash = new byte[hexString.Length / 2];
            char[] stringArray = hexString.ToUpper().ToCharArray();

            for (int i = 0; i < stringArray.Length; i += 2)
            {
                int major = stringArray[i] >= 'A' ? stringArray[i] - 'A' + 10 : stringArray[i] - '0';
                int minor = stringArray[i + 1] >= 'A' ? stringArray[i + 1] - 'A' + 10 : stringArray[i + 1] - '0';
                hash[i / 2] = (byte)(major * 16 + minor);
            }
            return hash;
        }
    }
}
