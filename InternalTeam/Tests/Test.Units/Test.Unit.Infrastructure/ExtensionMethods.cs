using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Infrastructure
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

        public static int ToInt(this string obj)
        {
            return int.Parse(obj);
        }

        public static bool ToSafeBool(this string obj)
        {
            bool.TryParse(obj, out bool res);
            return res;
        }

        public static bool ToBool(this string obj)
        {
            return bool.Parse(obj);
        }

        public static decimal ToSafeDecimal(this string obj, decimal defaultValue = 0)
        {
            var flag = decimal.TryParse(obj, out decimal res);
            return flag ? res : defaultValue;
        }

        public static long ToSafeLong(this string obj, long defaultValue = 0)
        {
            var flag = long.TryParse(obj, out long res);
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

        public static byte[] ConvertToBytes(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }

        public static string ConvertToString(this byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }

        public static string ConvertToBase64String(this string str)
        {
            return Convert.ToBase64String(str.ConvertToBytes());
        }

        public static string GetXmlPropValue(this XContainer element, string propName)
        {
            var res = element.Descendants().Single(n => n.Name.LocalName == propName)?.Value;
            return res.ToSafeString();
        }

        public static XElement LoadXml(this string str)
        {
            return XElement.Load(new MemoryStream(str.ConvertToBytes()));
        }

        public static XElement LoadXml(this byte[] bytes)
        {
            return XElement.Load(new MemoryStream(bytes));
        }

        public static string GetJsonStrPropValue(this string serialData, string path)
        {
            var o = JObject.Parse(serialData);
            return o.SelectToken(path).ToSafeString();
        }

        public static string GetJsonPropValue(this JObject obj, string path)
        {
            return obj.SelectToken(path).ToSafeString();
        }

        public static JObject ToJobject(this string serialData)
        {
            return JObject.Parse(serialData);
        }

        public static JArray ToJArray(this string serialData)
        {
            return JArray.Parse(serialData);
        }

        public static string ToDateTimeWithFormat(this string input, string format, string newFormat)
        {
            return DateTime.ParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None).ToString(newFormat);
        }

        public static XElement RemoveXmlNamespaces(this XElement xElement)
        {
            if (xElement.HasElements)
                return new XElement(xElement.Name.LocalName, xElement.Elements().Select(RemoveXmlNamespaces));

            var element = new XElement(xElement.Name.LocalName)
            {
                Value = xElement.Value
            };

            return element;
        }

        public static string XmlStringToJsonString(this string xml)
        {
            var x = XElement.Parse(xml).RemoveXmlNamespaces();
            return JsonConvert.SerializeXNode(x, Newtonsoft.Json.Formatting.None, true);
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

        public static string ReplaceRegex(this string data, string oldString, string newString)
        {
            Regex regex = new Regex(oldString);
            data = regex.Replace(data, newString);

            return data;
        }

        public static TheoryData<InputTest> SetInputTest<T>(this List<T> objects, string rsCodeResource)
        {
            var theoryData = new TheoryData<InputTest>();
            foreach (var item in objects)
            {
                var xml = item.SerializeToXml();
                theoryData.Add(InputTest.Set(new[] { rsCodeResource.ToSafeInt() }, xml));
            }

            return theoryData;
        }

        public static TheoryData<InputTest> SetInputTest<T>(this List<T> objects)
        {
            var theoryData = new TheoryData<InputTest>();
            foreach (var item in objects)
            {
                var xml = item.SerializeToXml();
                theoryData.Add(InputTest.Set(null, xml));
            }

            return theoryData;
        }

        public static string SerializeToXml<T>(this T value)
        {
            if (value == null)
                return string.Empty;

            try
            {
                var xmlserializer = new XmlSerializer(typeof(T));
                var stringWriter = new StringWriter();

                using var writer = XmlWriter.Create(stringWriter);
                xmlserializer.Serialize(writer, value);
                return stringWriter.ToString();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}