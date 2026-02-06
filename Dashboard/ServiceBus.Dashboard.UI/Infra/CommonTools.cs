using ServiceBus.Dashboard.Api.SharedModel.Models;
using ServiceBus.Dashboard.Api.SharedModel.Security;
using System;
using System.ComponentModel;
using System.IO;
using Telerik.DataSource.Extensions;

namespace ServiceBus.Dashboard.UI.Infra
{
    public static class CommonTools
    {
        public static List<KeyValuePair<T, string>> GetEnumLists<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T)).Cast<T>().Select(m => new KeyValuePair<T, string>(m, m.ToDescriptionString())).OrderBy(m => m.Key).ToList();
        }

        public static string ToDescriptionString<T>(this T val) where T : Enum
        {
            if (val is null) return "";
            try
            {
                DescriptionAttribute[] attributes =
                    (DescriptionAttribute[])val?
                    .GetType()?
                    .GetField(val.ToString())?
                    .GetCustomAttributes(typeof(DescriptionAttribute), false);
                return attributes is not null && attributes.Length > 0 ? attributes[0].Description : val.ToString();
            }
            catch { return val.ToString(); }

        }

        public static T GetEnumFromValue<T>(int val) where T : Enum
        {
            if (!Enum.IsDefined(typeof(T), val)) return (T)default;
            return (T)Enum.ToObject(typeof(T), val);
        }

        public static T GetEnumOfString<T>(string val) where T : Enum
        {
            if (string.IsNullOrEmpty(val)) return (T)default;
            return (T)Enum.Parse(typeof(T), val, true);
        }

        public static string GetInputOutputFullNameWarning(this string path, IEnumerable<AssemblyBasicInfoModel> list) 
        {
            var fullName = path.GetInputOutputFullName(list);
            if (string.IsNullOrEmpty(fullName))
            {
                return path + " " + "تایپ ورودی خروجی موجود نیست یا غیر فعال است.";
            }
            return fullName;
        }
        public static string GetInputOutputFullName(this string path, IEnumerable<AssemblyBasicInfoModel> list)
        {
            return list?.FirstOrDefault(f => f.Path == path)?.FullName;
        }

        public static void AddRangeNotNull<T>(this ICollection<T> self, IEnumerable<T> list)
        {
            if (self != null && list != null ) self.AddRange(list);
        }

    }
}
