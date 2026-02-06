using Mediator.Harim.General.v2.Shares;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2.Helpers
{
    internal static class CommonHelper
    {
        public static string GetBasicAuth(string sharedSecret, string userName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);
            var password = "v1," + unixTimestamp + "," + ConvertToHMAC_SHA256(unixTimestamp,sharedSecret);
            var authorization = $"{GenerateOtpConst.Basic} {Convert.ToBase64String(Encoding.UTF8.GetBytes(userName + ":" + password))}";
            return authorization;
        }
        public static string ConvertToHMAC_SHA256(this string message, string secret)
        {
            var encoding = new UTF8Encoding();
            var key = encoding.GetBytes(secret);
            var myhmacsha256 = new HMACSHA256(key);
            var byteArray = encoding.GetBytes(message);
            var stream = new MemoryStream(byteArray);
            var result = myhmacsha256.ComputeHash(stream)
                .Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());

            return result;
        }
    }
}
