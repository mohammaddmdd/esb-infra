using Microsoft.AspNetCore.Http;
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

namespace Simulator.Models
{
    public static class Extensions
    {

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
                var ran = new string(Enumerable.Repeat(chars,length).Select(a=>a[random.Next(a.Length)]).ToArray());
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
                responseBody = responseBody.Replace(match.Groups[0].ToString(), GetNextSeqNumber().ToString().PadLeft(paddLeft,'0'));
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
                responseBody = responseBody.Replace(match.Groups[0].ToString(), GetNextReferenceNumber().ToString().PadLeft(paddLeft,'0'));
            }
            return responseBody;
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
        public static string FillSoapActionHeaderIfEmpty(this HttpContext context, byte[] requestBodyBytes)
        {
            var action = "";
            //_logger.LogInformation("Try to FillSoapActionHeaderIfEmpty");
            try
            {
                action = context.Request.Headers["SOAPAction"];
                if (string.IsNullOrWhiteSpace(action) || action == "\"\"" && requestBodyBytes != null)
                {
                    using (var stream = new MemoryStream(requestBodyBytes))
                    {
                        if (requestBodyBytes.Length > 0)
                        {
                            var element = XElement.Load(stream);

                            if (element.Descendants().Any(n => n.Name.LocalName == "Header") && element.Descendants().Single(n => n.Name.LocalName == "Header").Elements()
                                    .Any(a => a.Name.LocalName == "Action"))
                                action = element.Descendants().Single(n => n.Name.LocalName == "Header").Elements()
                                    .First(a => a.Name.LocalName == "Action").Value.Split('/').Last();

                            if (string.IsNullOrWhiteSpace(action) || action == "\"\"")
                                action = element.Descendants().Single(n => n.Name.LocalName == "Body").Elements().First().Name.LocalName;
                        }
                        //else
                        //    _logger.LogWarning("FillSoapActionHeaderIfEmpty failed requestBody Empty.");
                    }
                }
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "FillSoapActionHeaderIfEmpty failed.");
            }

            //_logger.LogInformation($"FillSoapActionHeaderIfEmpty finished. SoapAction: {(string.IsNullOrEmpty(action) ? "is null" : action)}.");
            return action;
        }
    }
}
