using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Shaparak.SatnaTransferRequest.Start.Helpers
{
    public static class CommonHelper
    {
        public static T JsonDeserializeCheckDuplicate<T>(this string jsonString, List<ErrorItemWithValue> errorList, ILogger logger)
        {
            var result = default(T);
            try
            {
                JToken.Parse(jsonString.ToLower(), new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                result = jsonString.JsonDeserialize<T>();
            }
            catch (JsonReaderException e)
            {
                if (errorList == null)
                    errorList = new List<ErrorItemWithValue>();

                var obj = JToken.Parse(jsonString, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Ignore });
                var index = e.Path.SplitString(".").FirstOrDefault().Trim('[', ']').ToSafeInt();
                var path = e.Path.SplitString(".").LastOrDefault();
                var prop = ((JObject)obj[index]).Properties().Last(w => w.Name.Equals(path, StringComparison.OrdinalIgnoreCase));

                var rgx = new Regex($"{prop.Name}");
                jsonString = rgx.Replace(jsonString, $"###***_{Guid.NewGuid()}", 1);

                if (!errorList.Any(e => string.Equals(e.ParamPath, prop.Path, StringComparison.OrdinalIgnoreCase)))
                {
                    errorList.Add(new ErrorItemWithValue
                    {
                        ParamName = prop.Name,
                        Code = 1733,
                        Desc = "ورودی درخواست دارای پارامتر تکراری می باشد",
                        ParamPath = prop.Path,
                        Values = new List<object>() { prop.Value.Type == JTokenType.Null ? "null" : prop.Value.ToSafeString()?.Replace("\r", "")?.Replace("\n", "") }
                    });
                }

                result = jsonString.JsonDeserializeCheckDuplicate<T>(errorList, logger);
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, e);
            }
            return result;
        }

        public static long GetTotalMillisecondTransactionDate(DateTime transactionDate)
        {
            var sourceDate = new DateTime(1970, 1, 1);
            var span = transactionDate - sourceDate;
            var longTransactionDate = (long)span.TotalMilliseconds;
            return longTransactionDate;
        }

        public static DateTime? TimeStampToLocalTime(this string date)
        {
            if (string.IsNullOrEmpty(date)) return null;
            return new DateTime(1970, 1, 1).AddMilliseconds(double.Parse(date)).ToLocalTime();
        }

        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
            {
                configValue = dispatcherMessage.ApiOptions[configName];
                return configValue;
            }
        }        
        public static string RemoveSpecialChar(this string str, string regex)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(regex) || string.IsNullOrEmpty(str)) return str;

                str = Regex.Replace(str, regex, string.Empty);

                return str;
            }
            catch (Exception)
            {
                return str;
            }
        }
    }
}
