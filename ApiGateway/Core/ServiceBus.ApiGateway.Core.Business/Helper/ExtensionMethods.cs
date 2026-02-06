using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Buffers;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public static class ExtensionMethods
    {
        //public static long GetObjectSize(this object o)
        //{
        //    try
        //    {
        //        long size = 0;
        //        using (Stream s = new MemoryStream())
        //        {
        //            BinaryFormatter formatter = new BinaryFormatter();
        //            formatter.Serialize(s, o);
        //            size = s.Length;
        //        }

        //        return size;
        //    }
        //    catch (System.Exception exception)
        //    {
        //        return 0;
        //    }
        //}

        public static byte[] ReadAsByteArray(this Stream input)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                input.CopyTo(ms);
                input.Position = 0;
                return ms.ToArray();
            }
        }

        public static byte[] JoinArrays(this IEnumerable<byte[]> arrays)
        {
            int offset = 0;
            byte[] fullArray = new byte[arrays.Sum(a => a.Length)];
            foreach (byte[] array in arrays)
            {
                Buffer.BlockCopy(array, 0, fullArray, offset, array.Length);
                offset += array.Length;
            }

            return fullArray;
        }


        private static readonly ArrayPool<byte> ArrayPool = ArrayPool<byte>.Create(8388608, 1000);


        public static string ConvertToString(this byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }


        public static bool IsBase64(this string str)
        {
            try
            {
                Convert.FromBase64String(str);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsBase64Image(this string str)
        {
            try
            {
                byte[] byteBuffer = Convert.FromBase64String(str);
                MemoryStream memoryStream = new MemoryStream(byteBuffer);
                memoryStream.Position = 0;
                var bmpReturn = (Bitmap)Bitmap.FromStream(memoryStream);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static string GetImageBase64String()
        {
            string result = string.Empty;
            StreamReader streamReader = new StreamReader("D:\\Downloads\\02.png");
            Bitmap bmp = new Bitmap(streamReader.BaseStream);
            streamReader.Close();
            result = bmp.BmpToBase64String(ImageFormat.Png);
            return result;
        }


        private static string BmpToBase64String(this Bitmap bmp, ImageFormat imageFormat)
        {
            string base64String = string.Empty;

            MemoryStream memoryStream = new MemoryStream();
            bmp.Save(memoryStream, imageFormat);

            memoryStream.Position = 0;
            byte[] byteBuffer = memoryStream.ToArray();

            memoryStream.Close();

            base64String = Convert.ToBase64String(byteBuffer);
            byteBuffer = null;

            return base64String;
        }

        public static byte[] ConvertToBytes(this string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }

        public static string GetShamsiDateString(this DateTime datetime)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
        }

        public static string GetTimeString(this DateTime datetime)
        {
            return $"{datetime:HHmmssfff}";
        }

        public static string AddSlashToDateString(this string dateString)
        {
            if (dateString.Length < 7)
                return dateString;
            return dateString.Substring(0, 4) + "/" + dateString.Substring(4, 2) + "/" + dateString.Substring(6);
        }

        public static string AddColonToTimeString(this string timeString)
        {
            if (timeString.Length < 4)
                return timeString;
            return timeString.Substring(0, 2) + ":" + timeString.Substring(2, 2) + ":" + (string.IsNullOrWhiteSpace(timeString.Substring(4)) ? "00" : timeString.Substring(4, 2)) + ".0";
        }

        public static string GetRequestBodyLogMessage(this byte[] bytes, List<string> nologItems, string contentType)
        {
            string text = string.Empty;

            if (string.IsNullOrEmpty(contentType) == false && contentType.Contains("multipart/form-data"))
                text = "****";
            else
            {
                text = bytes.ConvertToString();
                string pattern;
                text = text.Replace("\n", string.Empty);
                if (!string.IsNullOrEmpty(text))
                {
                    nologItems?.ForEach(item =>
                    {
                        pattern = $@"((?<=((?<!\\)""{item}(?<!\\)""[ ]*:[ ]*)((?<!\\)"")).*?(?=(?<!\\)""))|((?<=(\\""{item}\\""[ ]*:[ ]*)\\"").*?(?=(\\"")))|((?<=(\\""{item}\\""[ ]*:[ ]*))(null|(\d)+))|((?<=((?<!\\)""{item}(?<!\\)""[ ]*:[ ]*))(null|(\d)+))";
                        text = Regex.Replace(text, pattern, "****", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    });
                }
            }
            return text;
        }

        public static string GetRequestBodyLogMessage(this string text, List<string> nologItems, string contentType)
        {
            string pattern;
            text = text.Replace("\n", string.Empty);
            if (string.IsNullOrEmpty(text))
                return "";

            nologItems?.ForEach(item =>
            {
                pattern = $@"((?<=((?<!\\)""{item}(?<!\\)""[ ]*:[ ]*)((?<!\\)"")).*?(?=(?<!\\)""))|((?<=(\\""{item}\\""[ ]*:[ ]*)\\"").*?(?=(\\"")))|((?<=(\\""{item}\\""[ ]*:[ ]*))(null|(\d)+))|((?<=((?<!\\)""{item}(?<!\\)""[ ]*:[ ]*))(null|(\d)+))";
                text = Regex.Replace(text, pattern, "****", RegexOptions.IgnoreCase | RegexOptions.Multiline);
            });

            return text;
        }

        public static string Sanitize(this string text, List<string> nologItems, string contentType)
        {
            if (string.IsNullOrEmpty(text))
                return "";
            if (nologItems == null || !nologItems.Any())
                return text;
            if (string.IsNullOrEmpty(contentType) == false && contentType.Contains("multipart/form-data"))
                text = "****";
            else
            {
                string pattern;
                text = text.Replace("\n", string.Empty);
                if (!string.IsNullOrEmpty(text))
                {
                    nologItems?.ForEach(item =>
                    {
                        pattern = $@"((?<=((?<!\\)""{item}(?<!\\)""[ ]*:[ ]*)((?<!\\)"")).*?(?=(?<!\\)""))|((?<=(\\""{item}\\""[ ]*:[ ]*)\\"").*?(?=(\\"")))|((?<=(\\""{item}\\""[ ]*:[ ]*))(null|(\d)+))|((?<=((?<!\\)""{item}(?<!\\)""[ ]*:[ ]*))(null|(\d)+))";
                        text = Regex.Replace(text, pattern, "****", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                    });
                }
            }
            return text;
        }

        public static string GetEndpointBodyLogMessage(this byte[] bytes, List<string> nologItems, string contentType)
        {
            if (!string.IsNullOrEmpty(contentType) && contentType.Contains("multipart/form-data"))
                return "****";

            string pattern;
            string logBody = bytes.ConvertToString();
            if (!string.IsNullOrEmpty(logBody))
            {
                nologItems?.ForEach(item =>
                {
                    pattern = $@"(((?<=(<{item}.*?>)).*?(?=(</{item}.*?>))))|((?<=(""{item}""[ ]*:[ ]*)"").*?(?=("")))|((?<=(""{item}""[ ]*:[ ]*))(null|(\d)+))";
                    logBody = Regex.Replace(logBody, pattern, "****", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                });
            }
            return logBody;
        }

        public static string RemoveQueryStringKeys(this string url, List<string> noLogItems)
        {
            string newUrl = url;
            string pattern = string.Empty;
            if (!string.IsNullOrEmpty(url))
            {
                noLogItems?.ForEach(item =>
                {
                    pattern = $@"\A?{item}=[^&]*";
                    newUrl = Regex.Replace(newUrl, pattern, item + "=****", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                });
            }
            return newUrl;
        }

        public static string RemoveQueryStringKeys(this string url)
        {
            string newUrl = url;
            if (!string.IsNullOrEmpty(url))
            {
                string pattern = @"\A?=[^&]*";
                newUrl = Regex.Replace(url, pattern, "=****", RegexOptions.IgnoreCase | RegexOptions.Multiline);
            }
            return newUrl;
        }

        public static string ReadyToLog(this string text, List<MediatorRegexSmallModel> models, string contentType)
        {
            if (!string.IsNullOrEmpty(contentType) && contentType.Contains("multipart/form-data"))
                return "Content is File";
            if (string.IsNullOrWhiteSpace(text))
                return "";
            if (models == null || !models.Any())
                return text;

            try
            {
                models.ForEach(s => text = Regex.Replace(text, s.Pattern, s.ReplacePattern, RegexOptions.IgnoreCase | RegexOptions.Multiline));
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }

            return text;
        }

        public static string ReadyToLog(this string text, List<MediatorRegexSmallModel> models)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "";
            if (models == null || !models.Any())
                return text;

            try
            {
                models.ForEach(s => text = Regex.Replace(text, s.Pattern, s.ReplacePattern, RegexOptions.IgnoreCase | RegexOptions.Multiline));
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }

            return text;
        }

        public static string ReadyToLog(this string text, List<ModuleApiRegexSmallModel> models, string contentType)
        {
            if (!string.IsNullOrEmpty(contentType) && contentType.Contains("multipart/form-data"))
                return "Content is File";

            if (string.IsNullOrWhiteSpace(text))
                return "";

            if (models == null || !models.Any())
                return text;

            try
            {
                models.ForEach(s => text = Regex.Replace(text, s.Pattern, s.ReplacePattern, RegexOptions.IgnoreCase | RegexOptions.Multiline));
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }

            return text;
        }

        public static string SafeGetString(this SqlDataReader reader, int colIndex)
        {
            if (!reader.IsDBNull(colIndex))
                return reader.GetString(colIndex);
            return string.Empty;
        }

        public static string SafeGetString(this OracleDataReader reader, int colIndex)
        {
            if (!reader.IsDBNull(colIndex))
                return reader.GetString(colIndex);
            return string.Empty;
        }

        public static void ValidateNumericStringList(this List<string> numbers, string collectionName, int wrongInputRsCode = 1038, int requiredInputRsCode = 3064)
        {
            var errorItems = new List<ErrorItem>();

            if (numbers == null || !numbers.Any())
            {
                errorItems.Add(new ErrorItem { Code = wrongInputRsCode, ParamName = collectionName, ParamPath = collectionName });
            }
            else
            {
                for (int i = 0; i < numbers.Count; i++)
                {
                    if (string.IsNullOrEmpty(numbers[i]))
                    {
                        errorItems.Add(new ErrorItem { Code = requiredInputRsCode, ParamName = collectionName, ParamPath = $"{collectionName}[{i}]" });
                    }
                    else if (numbers[i].Any(ch => !char.IsDigit(ch)))
                    {
                        errorItems.Add(new ErrorItem { Code = wrongInputRsCode, ParamName = collectionName, ParamPath = $"{collectionName}[{i}]" });
                    }
                }
            }

            if (errorItems.Any())
            {
                throw new MediatorException("Invalid NumericString List.", wrongInputRsCode, errorItems);
            }
        }
    }
}
