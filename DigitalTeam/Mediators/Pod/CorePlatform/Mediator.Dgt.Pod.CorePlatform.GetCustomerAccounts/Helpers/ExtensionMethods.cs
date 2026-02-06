using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Globalization;

namespace Mediator.Dgt.PodDgt.GetCustomerAccounts.Helpers
{
    public static class ExtensionMethods
    {
        public static DateTime? ToSafeDateTimeWithoutDefault(this long? diffMiliseconds, ILogger logger)
        {
            DateTime? result = null;
            try
            {
                if (diffMiliseconds != null && diffMiliseconds != 0)
                {
                    result = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    result = result.Value.AddMilliseconds(diffMiliseconds.Value);
                }
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorOutFlowCatch("Error_ToSafeDateTimeWithoutDefault", ex);
            }
            return result;
        }

        public static string ToShamsiDateTime(this DateTime dateTime, ILogger logger)
        {
            string result;
            try
            {
                PersianCalendar pc = new();
                result = $"{pc.GetYear(dateTime)}/{pc.GetMonth(dateTime)}/{pc.GetDayOfMonth(dateTime)} - {pc.GetHour(dateTime)}:{pc.GetMinute(dateTime)}:{pc.GetSecond(dateTime)}";
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorOutFlowCatch("Error_ToShamsiDateTime", ex);
            }
            return result;
        }

        public static bool IsExceded(this int? size, int maxSize) => size > maxSize;
    }
}
