using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.Extensions.Configuration;
using Exception = System.Exception;
using System.Configuration;


namespace ServiceBus.ApiGateway.Core.Business.Options
{
    [AttributeUsage(AttributeTargets.Property)]
    public class IsEncryptedAttribute : Attribute { }

    public static partial class SystemSettings
    {
        public static RequestManagerOptions RequestManagerOptions { get; set; } = new RequestManagerOptions();
        public static DispatcherOptions DispatcherOptions { get; set; } = new DispatcherOptions();
        public static QueueConfiguration QueueConfiguration { get; set; } = new QueueConfiguration();
        public static QueueRequestOption QueueRequestOptions { get; set; } = new QueueRequestOption();
        public static EventBusOptions EventBusOptions { get; set; } = new EventBusOptions();
        public static IBMQueueRequestOption IBMQueueRequestOptions { get; set; } = new IBMQueueRequestOption();
    }

    public static partial class SystemSettings
    {
        private static DateTime _modifyDate = DateTime.MinValue;
        public static string PrivateKey { get; private set; }

        public static void InitializeSettings(string encryptionKey, IConfigurationRoot _configuration)
        {
            PrivateKey = encryptionKey;

            QueueConfiguration.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
            QueueRequestOptions.Set(_configuration.GetSection("QueueRequestOptions").Get<QueueRequestOption>());
            DispatcherOptions.Set(_configuration.GetSection("DispatcherOptions").Get<DispatcherOptions>());
            RequestManagerOptions.Update(_configuration.GetSection("RequestManagerOptions").Get<RequestManagerOptions>());
            EventBusOptions.Set(_configuration.GetSection("EventBusOptions").Get<EventBusOptions>());
        }

        public static string GetApplicationRoot()
        {
            var exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
            var appPathMatcher = new Regex(@"(?<!fil)[A-Za-z]:\\+[\S\s]*?(?=\\+bin)");
            var appRoot = appPathMatcher.Match(exePath).Value;
            return appRoot;
        }

        public static void UpdateSettings(IConfigurationRoot _configuration)
        {
            try
            {
                QueueConfiguration.Set(_configuration.GetSection("QueueConfiguration").Get<QueueConfiguration>());
                QueueRequestOptions.Set(_configuration.GetSection("QueueRequestOptions").Get<QueueRequestOption>());
                DispatcherOptions.Set(_configuration.GetSection("DispatcherOptions").Get<DispatcherOptions>());
                RequestManagerOptions.Update(_configuration.GetSection("RequestManagerOptions").Get<RequestManagerOptions>());
                EventBusOptions.Set(_configuration.GetSection("EventBusOptions").Get<EventBusOptions>());

                StaticLogger.Logger.Debug("Settings file is updated.");
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }
        }


        internal static void UpdateSettings()
        {
            try
            {
                List<string> settingsDirectories = new List<string>() {
                    Path.Combine(GetApplicationRoot(), "appsettings.json") ,
                    Path.Combine(GetApplicationRoot(), "appsettingspernode.json")
                };
                var modifyDate = _modifyDate;

                foreach (var settingsDirectory in settingsDirectories)
                {
                    if (!File.Exists(settingsDirectory))
                    {
                        StaticLogger.Logger.Warning($"AppsettingsNotFound. Directory: {settingsDirectory}.");
                        continue;
                    }

                    var lastWriteTime = File.GetLastWriteTime(settingsDirectory);
                    if (lastWriteTime <= modifyDate)
                        continue;

                    StaticLogger.Logger.Debug("Settings file is updated.");



                    var settingString = File.ReadAllText(settingsDirectory);
                    var settingFileJsonObject = JObject.Parse(settingString);

                    foreach (var item in settingFileJsonObject)
                    {
                        var systemSettingsProp = typeof(SystemSettings).GetProperties()
                            .SingleOrDefault(a => a.Name == item.Key);

                        if (systemSettingsProp == null)
                            continue;

                        var systemSettingsPropValue = systemSettingsProp.GetValue(systemSettingsProp);

                        var innerTypeProps = systemSettingsProp.PropertyType.GetProperties();

                        foreach (var innerItem in item.Value.Children())
                        {
                            var propName = ((JProperty)innerItem).Name;
                            var isEncrypted = propName.StartsWith("#");
                            if (isEncrypted)
                                propName = propName.TrimStart('#');

                            var innerProp = innerTypeProps.SingleOrDefault(a => a.Name == propName);
                            if (innerProp == null)
                                continue;

                            var innerPropValue = innerProp.GetValue(systemSettingsPropValue);

                            if (!innerProp.PropertyType.IsDictionary())
                            {

                                var settingFileValue = ((JProperty)innerItem).Value.ToType(innerProp);
                                if (isEncrypted)
                                    settingFileValue = DecRsa(settingFileValue.ToSafeString());

                                if (innerPropValue.ToSafeString() != settingFileValue.ToSafeString())
                                {
                                    StaticLogger.Logger.Information($"Setting is changing. Key: {propName}, OldValue: {innerPropValue}, NewValue: {settingFileValue}.");
                                    innerProp.SetPropValue(systemSettingsPropValue, settingFileValue, false);
                                }
                            }
                            else if (innerProp.PropertyType.IsGenericType && innerProp.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                                continue;
                            else
                            {
                                var dic = ((JProperty)innerItem).Value.ToObject<Dictionary<string, string>>();
                                var settingDic = innerPropValue as Dictionary<string, string>;
                                foreach (var dicItem in dic)
                                {
                                    var dicItemKey = dicItem.Key;
                                    var dicItemValue = dicItem.Value;
                                    if (dicItemKey.StartsWith("#"))
                                    {
                                        dicItemKey = dicItemKey.TrimStart('#');
                                        dicItemValue = DecRsa(dicItemValue);
                                    }

                                    if (settingDic.Any(a => a.Key == dicItemKey))
                                    {
                                        if (settingDic[dicItemKey].ToSafeString() != dicItemValue.ToSafeString())
                                        {
                                            StaticLogger.Logger.Information($"Setting is changing. Key: {dicItemKey}.");
                                            settingDic[dicItemKey] = dicItemValue;
                                        }
                                    }
                                    else
                                    {
                                        settingDic.Add(dicItemKey, dicItemValue);
                                        StaticLogger.Logger.Information($"Setting added. Key: {dicItemKey}, Value: {dicItem.Value}.");
                                    }
                                }
                            }
                        }
                    }

                    if (lastWriteTime > _modifyDate)
                        _modifyDate = lastWriteTime;
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }
        }
        private static bool IsDictionary(this Type o)
        {
            if (o == null) return false;
            return
                   o.IsGenericType &&
                   o.GetGenericTypeDefinition().IsAssignableFrom(typeof(Dictionary<,>));
        }
        private static object ToType(this object value, PropertyInfo item)
        {
            return Convert.ChangeType(value, item.PropertyType);
        }
        private static void SetPropValueByConvert(this PropertyInfo item, object obj, object value, bool isEncrypted)
        {
            if (item.PropertyType.IsGenericType && item.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                return;


            //object d;
            //if (item.PropertyType.IsGenericType && item.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
            //{
            //    if (value is null)
            //        d = null;
            //    else
            //        d = Convert.ChangeType(null, item.PropertyType.GetGenericArguments()[0]);
            //}
            //else
            //{
            //    d = Convert.ChangeType(value, item.PropertyType);
            //}

            //var nullableType = Nullable.GetUnderlyingType(item.PropertyType);
            //bool isNullableType = nullableType != null;
            //object decryptedValue;
            //if (isNullableType)
            //    decryptedValue = null;
            //else
            var decryptedValue = value;

            if (isEncrypted)
                decryptedValue = DecryptProperty(item, value);

            item.SetPropValue(obj, decryptedValue.ToType(item), false);
        }
        private static void SetPropValue(this PropertyInfo item, object obj, object value, bool isEncrypted)
        {
            if (item.PropertyType.IsGenericType && item.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                return;

            var decryptedValue = value;

            if (isEncrypted)
                decryptedValue = DecryptProperty(item, value);

            item.SetValue(obj, decryptedValue, null);
        }
        private static object DecryptProperty(PropertyInfo propInfo, object propertyValue)
        {
            if (propInfo.PropertyType != typeof(string))
                return propertyValue;

            var res = DecRsa(propertyValue.ToSafeString());

            return res;
        }
        private static string DecRsa(string text)
        {
            var csp = new RSACryptoServiceProvider();
            csp.FromXmlString(PrivateKey);

            var bytesCypherText = Convert.FromBase64String(text);
            var bytesPlainTextData = csp.Decrypt(bytesCypherText, false);

            var plainTextData = Encoding.Unicode.GetString(bytesPlainTextData);

            return plainTextData;
        }
    }
}