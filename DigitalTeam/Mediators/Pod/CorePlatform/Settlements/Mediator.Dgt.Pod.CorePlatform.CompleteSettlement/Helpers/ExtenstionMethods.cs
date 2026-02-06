using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Helpers
{
    public static class ExtenstionMethods
    {
        public static DateTime? ToSafeDateTime(this long? diffMilliseconds, ILogger logger)
        {
            DateTime? dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            try
            {
                if (diffMilliseconds != null && diffMilliseconds != 0)
                    dateTime = dateTime.Value.AddMilliseconds(diffMilliseconds.Value).ToLocalTime();
            }
            catch (Exception ex)
            {
                dateTime = null;
                logger.MediatorOutFlowCatch("Error_ToSafeDateTime", ex);
            }

            return dateTime;
        }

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

        public static string RemoveIBansIR(this string sheba, ILogger logger)
        {
            try
            {
                Regex regex = new Regex("[i-i r-r I-I R-R]");
                sheba = regex.Replace(sheba, "");
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_RemoveIBansIR", ex);
            }
            return sheba;

        }
    }
}