using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Mediator.SendSmsByDbRequest.Helpers
{
    public static class GeneralExtentionMthod
    {
        public static string GetMatch(this string str, string rejex, ILogger logger)
        {
            var response = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(rejex)) return response;

                var rej = new Regex(rejex);
                var match = rej.Match(str);
                if (match.Success)                
                    response = match.Value;                    
                
                return response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return response;
            }
        }

        public static string RplaceSpecialChar(this string str, Dictionary<string, string> rejexs, ILogger logger)
        {
            try
            {
                if (rejexs == null || !rejexs.Any() || string.IsNullOrEmpty(str)) return str;

                foreach (var item in rejexs)
                    str = Regex.Replace(str, item.Key, item.Value);

                return str;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return str;
            }
        }

        public static string ToPersianString(this string text)
        {
            var dic = new Dictionary<string, string>() {
                { "ك", "ک" },                             
                { "ى", "ی" },
                { "ي", "ی" },
                { "١", "۱" },
                { "٢", "۲" },
                { "٣", "۳" },
                { "٤", "۴" },
                { "٥", "۵" },
                { "٦", "۶" },
                { "٧", "۷" },
                { "٨", "۸" },
                { "٩", "۹" },
                { "٠", "۰" }
            };

            foreach (var item in dic)
                text = text.Replace(item.Key, item.Value);

            return text;
        }

        public static string ToMD5Hash(this string inputText, ILogger logger)
        {
            try
            {
                using var md5 = MD5.Create();
                byte[] inputBytes = Encoding.ASCII.GetBytes(inputText);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                var sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)                
                    sb.Append(hashBytes[i].ToString("X2"));             
                return sb.ToString();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return inputText;
            }
        }
    }
}
