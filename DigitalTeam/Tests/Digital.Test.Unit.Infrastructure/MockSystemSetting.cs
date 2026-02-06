using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;
using ServiceBus.ApiGateway.Core.Business;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Infrastructure
{
    public static class MockSystemSetting
    {
        private static DateTime _modifyDate = DateTime.MinValue;
        private static string _privatekey;
        public static void InitializeSettings()
        {
            _privatekey = "";

            DirectoryInfo directoryInfo = Directory.GetParent(Directory.GetCurrentDirectory());
            while (!directoryInfo.GetDirectories().Any(a => a.FullName.EndsWith("MediatorProjects")))
                directoryInfo = directoryInfo.Parent;
            var settingsDirectory = directoryInfo.ToSafeString() + @"\ApiGateway\ServiceBus.ApiGateway.NewWebApi\appsettings.json";

            var lastWriteTime = File.GetLastWriteTime(settingsDirectory);
            if (lastWriteTime <= _modifyDate)
                return;
            var settingString = File.ReadAllText(settingsDirectory);

            var settingsFileJsonObject = JObject.Parse(settingString);

            RedisConfigurations = settingsFileJsonObject["RedisConfigurations"].ToObject<RedisConfigurations>(); 

            var currentTypeProps = typeof(SystemSettings).GetProperties();
            foreach (var item in settingsFileJsonObject)
            {
                var currentProp = currentTypeProps.SingleOrDefault(a => a.Name == item.Key);

                if (currentProp == null)
                    continue;

                var obj = Activator.CreateInstance(currentProp.PropertyType);
                var currentInnerTypeProps = currentProp.PropertyType.GetProperties();

                foreach (var innerItem in item.Value.Children())
                {
                    var propName = ((JProperty)innerItem).Name;
                    var isEncrypted = propName.StartsWith("#");
                    if (isEncrypted)
                        propName = propName.TrimStart('#');
                    var currentInnerProp = currentInnerTypeProps.SingleOrDefault(a => a.Name == propName);
                    if (currentInnerProp == null)
                        continue;

                    if (currentInnerProp.PropertyType.IsDictionary())
                    {
                        var dic = ((JProperty)innerItem).Value.ToObject<Dictionary<string, string>>();
                        var encValues = new Dictionary<string, string>();

                        foreach (var dicItem in dic)
                        {
                            if (dicItem.Key.StartsWith("#"))
                                encValues.Add(dicItem.Key, DecRsa(dicItem.Value));
                        }

                        foreach (var dicItem in encValues)
                        {
                            dic.Remove(dicItem.Key);
                            dic.Add(dicItem.Key.TrimStart('#'), dicItem.Value);
                        }

                        currentInnerProp.SetPropValueByConvert(obj, dic, false);
                    }
                    else
                        currentInnerProp.SetPropValueByConvert(obj, ((JProperty)innerItem).Value, isEncrypted);
                }

                currentProp.SetPropValueByConvert(typeof(SystemSettings), obj, false);
            }

            _modifyDate = lastWriteTime;

        }
        private static bool IsDictionary(this Type o)
        {
            if (o == null) return false;
            return
                o.IsGenericType &&
                o.GetGenericTypeDefinition().IsAssignableFrom(typeof(Dictionary<,>));
        }

        private static string DecRsa(string text)
        {
            var csp = new RSACryptoServiceProvider();
            csp.FromXmlString(_privatekey);

            var bytesCypherText = Convert.FromBase64String(text);
            var bytesPlainTextData = csp.Decrypt(bytesCypherText, false);

            var plainTextData = Encoding.Unicode.GetString(bytesPlainTextData);

            return plainTextData;
        }
        private static void SetPropValueByConvert(this PropertyInfo item, object obj, object value, bool isEncrypted)
        {
            var decryptedValue = value;
            if (isEncrypted)
                decryptedValue = DecryptProperty(item, value);

            item.SetPropValue(obj, decryptedValue.ToType(item), false);
        }

        private static object DecryptProperty(PropertyInfo propInfo, object propertyValue)
        {
            if (propInfo.PropertyType != typeof(string))
                return propertyValue;

            var res = DecRsa(propertyValue.ToSafeString());

            return res;
        }

        private static object ToType(this object value, PropertyInfo item)
        {
            return Convert.ChangeType(value, item.PropertyType);
        }
        private static void SetPropValue(this PropertyInfo item, object obj, object value, bool isEncrypted)
        {
            var decryptedValue = value;

            if (isEncrypted)
                decryptedValue = DecryptProperty(item, value);

            item.SetValue(obj, decryptedValue, null);
        }

        public static RequestManagerOptions RequestManagerOptions { get; set; }
        public static DispatcherOptions DispatcherOptions { get; set; }
        public static QueueConfiguration QueueConfiguration { get; set; }
        public static RedisConfigurations RedisConfigurations { get; set; }
        public static RedisCacheConfigurations RedisCacheConfigurations { get; set; }

    }

}
