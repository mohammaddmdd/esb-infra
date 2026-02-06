
using System;
using System.Text;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.CardUpdate.Helpers
{
    public class CommonHelper
    {
        public static string ByteArrayToHex(byte[] bytes)
        {
            var hexString = new StringBuilder(bytes.Length * 2);
            foreach (var item in bytes)
                hexString.Append(item.ToString("X2"));

            return hexString.ToString().ToUpper();
        }


        public static List<string> SplitByLength(string str, int maxLength)
        {
            int index = 0;
            var strArray = new List<string>();
            while (index + maxLength < str.Length)
            {
                strArray.Add(str.Substring(index, maxLength));
                index += maxLength;
            }
            strArray.Add(str.Substring(index));
            return strArray;
        }

        public static byte[] HexToByteArray(string hex)
        {
            hex = hex.Replace("-", "");
            var raw = new byte[hex.Length / 2];
            for (var i = 0; i < raw.Length; i++)
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return raw;
        }
    }
}
