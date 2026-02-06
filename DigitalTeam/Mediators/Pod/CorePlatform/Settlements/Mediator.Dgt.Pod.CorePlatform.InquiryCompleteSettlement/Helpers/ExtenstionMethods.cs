using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Globalization;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Helpers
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

        public static bool IsSizeExceed(this int size, int maxSize) => size.ToSafeInt() > maxSize;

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
                result = null;
                logger.MediatorOutFlowCatch("Error_ConvertMillisecondToDateTimeString", ex);
            }

            return result;
        }
    }
}