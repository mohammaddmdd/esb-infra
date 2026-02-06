using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Xunit;

namespace Digital.Test.Unit.Infrastructure
{
    public static class ExtensionMethods
    {
        public static string ToSafeString(this object obj)
        {
            // returns the left-hand operand if the operand is not null; otherwise it returns string.Empty.
            return (obj ?? string.Empty).ToString();
        }

        public static int ToSafeInt(this string obj)
        {
            int.TryParse(obj, out int res);
            return res;
        }

        public static decimal ToSafeDecimal(this string obj, decimal defaultValue = 0)
        {
            var flag = decimal.TryParse(obj, out decimal res);
            return flag ? res : defaultValue;
        }

        public static T JsonDeserialize<T>(this string jsonString)
        {
            var result = default(T);
            List<string> errors = new List<string>();
            try
            {
                result = JsonConvert.DeserializeObject<T>(jsonString, new JsonSerializerSettings()
                {
                    Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                    {
                        string displayName = string.Empty;
                        //GetPropertyValue(typeof(T), args.ErrorContext.Member.ToString(), ref displayName);
                        //if (!string.IsNullOrWhiteSpace(displayName))
                        //    errors.Add(displayName);
                        var errorPropertyName = !(args.ErrorContext.Member is null) ? args.ErrorContext.Member.ToString() : args.ErrorContext.Path;
                        errors.Add(errorPropertyName);
                        args.ErrorContext.Handled = true;
                    }
                });
            }
            catch (Exception ex)
            {
                ex.Data.Add("Type", typeof(T));
            }

            if (result == null || errors.Any())
            {
                var exception = new JsonSerializationException();
                exception.Data.Add("JsonSerializationRequiredError", errors);
                throw exception;
            }

            return result;
        }

        public static string ToJson(this object obj)
        {
            var result = "";

            try
            {
                result = JsonConvert.SerializeObject(obj);
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        public static async Task<T> XmlDeserialize<T>(this string xmlString)
        {
            return await Task.Run(() =>
            {
                var reader = new XmlTextReader(new StringReader(xmlString));
                var serializer = new XmlSerializer(typeof(T));
                var serializedResult = (T)serializer.Deserialize(reader);
                return Task.FromResult(serializedResult);
            });
        }

        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds, string dateTimeFormat)
        {
            string result = null;
            if (diffMiliseconds != null && diffMiliseconds != 0)
            {
                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
            }
            return result;
        }

        public static string ToSafeStringDecimalFormat(this decimal? obj)
        {
            if (obj == null)
                return string.Empty;

            return obj.Value.ToString("0.0");
        }

        public static string GetPersianDateString(this DateTime datetime)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
        }

        public static string AddSlashToPersianDateString(this string dateString)
        {
            if (dateString.Length < 7)
                return dateString;
            return dateString.Substring(0, 4) + "/" + dateString.Substring(4, 2) + "/" + dateString.Substring(6);
        }

        public static string ConvertPersianDateTimeFormat(this string peresianDateTime, string newFormat)
        {
            PersianDateTimeHelper.TryParse(peresianDateTime, out var outPersianDateTime);
            var result = outPersianDateTime.ToString(newFormat);

            return result;
        }

        public static string ConvertSecondToDateTimeString(this long? diffSeconds, string dateTimeFormat)
        {
            string result = null;
            if (diffSeconds != null && diffSeconds != 0)
            {
                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                dateTime = dateTime.AddSeconds(diffSeconds.Value).ToLocalTime();
                result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
            }
            return result;
        }

        public static string SignSHA256(this string dataToSign, string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
                return null;

            CspParameters cspParameters = new CspParameters
            {
                KeyContainerName = containerName
            };

            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(cspParameters);
            byte[] signed = rSACryptoServiceProvider.SignData(Encoding.UTF8.GetBytes(dataToSign), new SHA256CryptoServiceProvider());
            var result = Convert.ToBase64String(signed);

            return result;
        }

        public static string ConvertToString(this byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }

        public static string ToSafeJson(this object obj)
        {
            var result = "";
            try
            {

                if (SystemSettings.RequestManagerOptions != null && SystemSettings.RequestManagerOptions.NormalizeDatetimeOnJson)
                    result = JsonConvert.SerializeObject(obj, new JsonSerializerSettings()
                    {
                        DateFormatString = SystemSettings.RequestManagerOptions.DatetimeFormat,
                        Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                        {
                            args.ErrorContext.Handled = true;
                        }
                    });
                else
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

        public static string ConvertMillisecondToDateTimeString(this long? diffMilliseconds, string dateTimeFormat)
        {
            string result = null;
            if (diffMilliseconds != null && diffMilliseconds != 0)
            {
                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                dateTime = dateTime.AddMilliseconds(diffMilliseconds.Value).ToLocalTime();
                result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
            }
            return result;
        }

        public static TheoryData<InputTest> SetInputTest<T>(this List<T> objects, string rsCodeResource)
        {
            var theoryData = new TheoryData<InputTest>();
            foreach (var item in objects)
            {
                theoryData.Add(InputTest.Set(new[] { rsCodeResource.ToSafeInt() }, item.ToJson()));
            }

            return theoryData;
        }

        public static TheoryData<InputTest> SetInputTest<T>(this List<T> objects)
        {
            var theoryData = new TheoryData<InputTest>();
            foreach (var item in objects)
            {
                theoryData.Add(InputTest.Set(null, item.ToJson()));
            }

            return theoryData;
        }

        public static TheoryData<InputTest> SetInputTest(this List<InputTest> objects)
        {
            var theoryData = new TheoryData<InputTest>();
            foreach (var item in objects)
            {
                theoryData.Add(item);
            }

            return theoryData;
        }

        public static string RemoveIBansIR(this string sheba)
        {
            try
            {
                Regex regex = new Regex("[i-i r-r I-I R-R]");
                sheba = regex.Replace(sheba, "");
            }
            catch
            {

            }
            return sheba;
        }

        public static byte[] ConvertToBytes(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }

        public static string GenerateRandomNumberLessThanMaxSize(this string value)
        {
            var maxSize = int.TryParse(value, out int _maxSzie) ? _maxSzie : 0;
            return RandomGenerator.IntegerMaker.Get(1, maxSize).ToSafeString();
        }

        public static string ReplaceRegex(this string data, string pattern, string newString)
        {
            Regex regex = new Regex(pattern);
            data = regex.Replace(data, newString);

            return data;
        }
    }
}