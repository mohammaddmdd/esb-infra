using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Helpers
{
    public static class ExtenstionMethods
    {
        public static string ConvertMillisecondToDateTimeString(this long? diffMilliseconds, string dateTimeFormat, ILogger logger)
        {
            string result = null;
            try
            {
                if (diffMilliseconds != null && diffMilliseconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMilliseconds.Value).ToLocalTime();
                    result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_ConvertMillisecondToDateTimeString", ex);
            }

            return result;
        }

        public static string ReplaceRegex(this string date, string oldString, string newString, ILogger logger)
        {
            string correctedWorkingDate = string.Empty;
            try
            {
                if (date != null)
                {
                    Regex regex = new Regex(oldString);
                    correctedWorkingDate = regex.Replace(date, newString);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_ReplaceRegex", ex);
                correctedWorkingDate = date;
            }

            return correctedWorkingDate;
        }


        internal static void AddOnNotNullWithStringComparison(this Dictionary<string, string> dictionary, string key, string value, StringComparison comparison)
        {
            var removeItem = dictionary.Keys.FirstOrDefault(k => string.Equals(k, key, comparison));
            if (!string.IsNullOrWhiteSpace(removeItem))
                dictionary.Remove(removeItem);

            dictionary.Add(key, value);
        }

    }
}