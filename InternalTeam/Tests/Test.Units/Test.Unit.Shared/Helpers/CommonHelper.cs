using System;
using System.Collections.Generic;
using System.Globalization;

namespace Test.Unit.Shared.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, long? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
        public static string GetShamsiDateString(DateTime datetime)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
        }
        public static string AddSlashToDateString(string dateString)
        {
            if (dateString.Length < 7)
                return dateString;
            return dateString.Substring(0, 4) + "/" + dateString.Substring(4, 2) + "/" + dateString.Substring(6);
        }

        public static string ToGregorianDateTimeStringWithFormat(string input, string inputFormat, string outputFormat)
        {
            var datetime = ToDateTimeWithFormat(input, inputFormat);
            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(datetime.Year, datetime.Month, datetime.Day, datetime.Hour, datetime.Minute, datetime.Second, datetime.Millisecond, pc);
            return dt.ToString(outputFormat);
        }

        public static DateTime ToDateTimeWithFormat(string input, string format)
        {
            return DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : DateTime.Now;
        }
    }
}