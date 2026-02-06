using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Simulator.Shared.Extensions
{
    public static class Extensions
    {
        public static string ToSafeJson(this object obj)
        {
            var result = "";
            try
            {
                result = JsonConvert.SerializeObject(obj, new JsonSerializerSettings()
                {
                    Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                    {
                        args.ErrorContext.Handled = true;
                    }
                });
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public static string ReplaceDatetimePersian(this string responseBody)
        {
            var r = new Regex("{{Datetime-P\\((.*?)\\)}}");
            var now = DateTime.Now;
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);
                var datetimePatern = match.Groups[1].ToString();
                var pc = new PersianCalendar();

                var datetime = new DateTime(pc.GetYear(now), pc.GetMonth(now),
                    pc.GetDayOfMonth(now), pc.GetHour(now), pc.GetMinute(now),
                    pc.GetSecond(now));
                responseBody = responseBody.Replace(match.Groups[0].ToString(), datetime.ToString(datetimePatern));
            }
            return responseBody;
        }
        public static string[] SplitString(this string input, string splitter)
        {
            return input.Split(new[] { splitter }, StringSplitOptions.RemoveEmptyEntries);
        }
        public static string ReplaceDatetime(this string responseBody)
        {
            var r = new Regex("{{Datetime\\((.*?)\\)}}");
            var now = DateTime.Now;
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);
                var datetimePatern = match.Groups[1].ToString();

                responseBody = responseBody.Replace(match.Groups[0].ToString(), now.ToString(datetimePatern));
            }
            return responseBody;
        }

        public static string ReplaceAddedDatetimePersian(this string responseBody)
        {
            var r = new Regex("{{AddedDatetime-P\\((.*?)\\)}}");
            var now = DateTime.Now;
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);
                var datetimePatern = match.Groups[1].ToString().Split(',');
                var pc = new PersianCalendar();

                long.TryParse(datetimePatern[1], out var milisecond);
                now = now.AddMilliseconds(milisecond);
                var datetime = new DateTime(pc.GetYear(now), pc.GetMonth(now),
                    pc.GetDayOfMonth(now), pc.GetHour(now), pc.GetMinute(now),
                    pc.GetSecond(now));
                responseBody = responseBody.Replace(match.Groups[0].ToString(), datetime.ToString(datetimePatern[0]));
            }
            return responseBody;
        }

        public static string ReplaceAddedDatetime(this string responseBody)
        {
            var r = new Regex("{{AddedDatetime\\((.*?)\\)}}");
            var now = DateTime.Now;
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);
                var datetimePatern = match.Groups[1].ToString().Split(',');

                long.TryParse(datetimePatern[1], out var milisecond);

                now = now.AddMilliseconds(milisecond);

                responseBody = responseBody.Replace(match.Groups[0].ToString(), now.ToString(datetimePatern[0]));
            }
            return responseBody;
        }

        public static string ReplaceGuid(this string responseBody)
        {
            var r = new Regex("{{Guid}}");
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);
                responseBody = responseBody.Replace(match.Groups[0].ToString(), Guid.NewGuid().ToString());
            }
            return responseBody;
        }

        private static Random random = new Random();

        public static string ReplaceRandomInt(this string responseBody)
        {
            var r = new Regex("{{RandomInt\\((.*?)\\)}}");
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);

                int.TryParse(match.Groups[1].ToString().Split(',')[0], out var from);
                int.TryParse(match.Groups[1].ToString().Split(',')[1], out var to);

                var randomNumber = random.Next(from, to);
                responseBody = responseBody.Replace(match.Groups[0].ToString(), randomNumber.ToString());
            }
            return responseBody;
        }
        public static string ReplaceRandomString(this string responseBody)
        {

            const string chars = "qwertyuiopasdfgjklmnbbvcxQWERTYUIOPASDFGHJKLZXCVBNM";
            var r = new Regex("{{RandomString\\((.*?)\\)}}");
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);

                int.TryParse(match.Groups[1].ToString().Split(',')[0], out var length);
                var ran = new string(Enumerable.Repeat(chars, length).Select(a => a[random.Next(a.Length)]).ToArray());
                responseBody = responseBody.Replace(match.Groups[0].ToString(), ran);
            }
            return responseBody;
        }
        private static Semaphore _seqCounterMutex = new Semaphore(1, 1);//Redis Change
        private static Semaphore _refNumberMutex = new Semaphore(1, 1);//Redis Change
        private static int _nextSeqCounter = 0;
        private static long _nextReferenceNumber = 0;
        private static long GetNextReferenceNumber()//Redis Change
        {
            _refNumberMutex.WaitOne();
            long result = _nextReferenceNumber;
            _nextReferenceNumber++;
            if (_nextReferenceNumber >= 99999999990)
                _nextReferenceNumber = 1000;
            _refNumberMutex.Release();
            return result;
        }

        private static int GetNextSeqNumber()//Redis Change
        {


            _seqCounterMutex.WaitOne();
            int result = _nextSeqCounter;
            _nextSeqCounter++;
            if (_nextSeqCounter >= 999990)
                _nextSeqCounter = 1;
            _seqCounterMutex.Release();
            return result;
        }
        public static string ReplaceUniqueInt(this string responseBody)
        {
            var r = new Regex("{{UniqueInt\\((.*?)\\)}}");
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);

                int.TryParse(match.Groups[1].ToString().Split(',')[0], out var paddLeft);
                responseBody = responseBody.Replace(match.Groups[0].ToString(), GetNextSeqNumber().ToString().PadLeft(paddLeft, '0'));
            }
            return responseBody;
        }
        public static string ReplaceUniquelong(this string responseBody)
        {
            var r = new Regex("{{Uniquelong\\((.*?)\\)}}");
            while (r.IsMatch(responseBody))
            {
                var match = r.Match(responseBody);
                int.TryParse(match.Groups[1].ToString().Split(',')[0], out var paddLeft);
                responseBody = responseBody.Replace(match.Groups[0].ToString(), GetNextReferenceNumber().ToString().PadLeft(paddLeft, '0'));
            }
            return responseBody;
        }

        public static string ReplaceNull(this string responseBody)
        {
            return responseBody ?? string.Empty;
        }
        public static string ConvertToString(this byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }
        public static string RemoveExtraCharacter(this string input)
        {
            return input.Replace("\t", "")
                .Replace("\n", "")
                .Replace("\r", "")
                .Replace(" ", "");
        }

        public static byte[] ToBytes(this string text)
        {
            return Encoding.UTF8.GetBytes(text);
        }

        public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue defaultValue = default(TValue))
        {
            TValue value;
            return dict.TryGetValue(key, out value) ? value : defaultValue;
        }

        public static string ToJson(this object obj)
        {
            var result = "";

            try
            {
                result = JsonConvert.SerializeObject(obj, Formatting.Indented, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public static T Deserialize<T>(this string jsonString)
        {
            return JsonConvert.DeserializeObject<T>(jsonString);
        }
        public static byte[] ConvertToBytes(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }
        public static string ToHashByte(this string text)
        {
            byte[] hashData;
            using (var sha1Hasher = new SHA1Managed())
            {
                var encoding = new UTF8Encoding();
                var data = encoding.GetBytes(text);
                hashData = sha1Hasher.ComputeHash(data);
                var stringBuilder = new StringBuilder(hashData.Length * 2);
                foreach (byte hash in hashData)
                    stringBuilder.Append(hash.ToString("X2"));
                return stringBuilder.ToString();
            }
        }

        public static int ToSafeInt(this object obj, int defaultValue = 0)
        {
            var flag = int.TryParse(obj.ToSafeString(), out int res);
            return flag ? res : defaultValue;
        }

        public static string ToSafeString(this object obj)
        {
            return (obj ?? string.Empty).ToString();
        }


        public static string ToSha256(this string rawData)
        {
            using (var sha256Hash = SHA256.Create())
            {
                var bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                return bytes.Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());
            }
        }

        public static byte[] FromHex(this string hex)
        {
            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return raw;
        }

        public static string ToHMAC_SHA256(this string message, string secret)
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
        public static byte[] ToHashText(this string text)
        {
            var sha1Hasher = new SHA1Managed();
            var encoding = new UTF8Encoding();
            var data = encoding.GetBytes(text);
            var hash = sha1Hasher.ComputeHash(data);
            return hash;
        }

    }
}