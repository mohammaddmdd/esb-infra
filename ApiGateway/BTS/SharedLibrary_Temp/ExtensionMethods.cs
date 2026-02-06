using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Newtonsoft.Json.Converters;

//todo @TL which palce to locate shared library?
namespace SharedLibrary_Temp
{
    public static class ExtensionMethods
    {
        public static bool ToSafeBool(this object obj)
        {
            bool.TryParse(obj.ToString(), out bool res);
            return res;
        }

        public static string ToSafeString(this object obj)
        {
            return (obj ?? string.Empty).ToString();
        }

        public static int ToSafeInt(this string obj)
        {
            int.TryParse(obj, out int res);
            return res;
        }

        public static int? ToSafeInt(this string obj, int? defValue)
        {
            return int.TryParse(obj, out int res) ? res : defValue;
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

        public static T JsonDeserializeUnsafe<T>(this string jsonString)
        {
            return JsonConvert.DeserializeObject<T>(jsonString);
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
        public static T JsonDeserializeWithSafeTime<T>(this object obj)
        {
            var result = default(T);
            try
            {
                result = JsonConvert.DeserializeObject<T>(obj.ToSafeString(),
                    new IsoDateTimeConverter { DateTimeFormat = "MM/dd/yyyy HH:mm:ss.fff", Culture = CultureInfo.InvariantCulture });
            }
            catch (Exception ex)
            { }

            return result;
        }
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

        public static string ToSha256(this string rawData)
        {
            using (var sha256Hash = SHA256.Create())
            {
                var bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                return bytes.Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());
            }
        }

        public static string SignWithRsa(this string text, string key)
        {
            var provider = new RSACryptoServiceProvider();
            provider.FromXmlString(key);
            var signature = provider.SignHash(text.ToHashText(), CryptoConfig.MapNameToOID("SHA1"));
            return signature.Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());
        }

        public static bool Verify(this string text, string signature, string key)
        {
            var provider = new RSACryptoServiceProvider();
            provider.FromXmlString(key);
            var hash = text.ToHashText();

            var result = provider.VerifyHash(hash, CryptoConfig.MapNameToOID("SHA1"), FromHex(signature));
            return result;
        }

        public static byte[] FromHex(string hex)
        {
            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return raw;
        }

        private static byte[] ToHashText(this string text)
        {
            var sha1Hasher = new SHA1Managed();
            var encoding = new UTF8Encoding();
            var data = encoding.GetBytes(text);
            var hash = sha1Hasher.ComputeHash(data);
            return hash;
        }

        public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue defaultValue = default)
        {
            TValue value;
            return dict.TryGetValue(key, out value) ? value : defaultValue;
        }

        public static int GetStringCheckSum(this string input) => input.Sum(c => c);

        public static string ToGregorianDate(this string shamsiDate)
        {
            var splitedShamsiDate = shamsiDate.Split('/');

            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(splitedShamsiDate[0].ToSafeInt(), splitedShamsiDate[1].ToSafeInt(), splitedShamsiDate[2].ToSafeInt(), pc);
            string gregorianDate = dt.ToShortDateString().ToSafeString();
            var splitedGregorian = gregorianDate.Split('/');
            return splitedGregorian[2] + "/" + splitedGregorian[1] + "/" + splitedGregorian[0];
        }

        public static T CloneObject<T>(this object source)
        {
            T result = Activator.CreateInstance<T>();
            return result;
        }

        public static string[] SplitString(this string input, string splitter)
        {
            return input.Split(new[] { splitter }, StringSplitOptions.RemoveEmptyEntries);
        }


        public static bool ToDateTimeWithFormat(this string input, string format, out DateTime? resultDateTime)
        {
            resultDateTime = DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : (DateTime?)null;
            return resultDateTime != null;
        }
        
        public static bool ToDateTimeWithFormat(this string input, string[] formats, out DateTime? resultDateTime)
        {
            resultDateTime = DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : (DateTime?)null;
            return resultDateTime != null;
        }

        public static T Clone<T>(this T source) where T : class
        {
            if (source == null)
                return null;

            var serilized = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(serilized);
        }
    }
}
