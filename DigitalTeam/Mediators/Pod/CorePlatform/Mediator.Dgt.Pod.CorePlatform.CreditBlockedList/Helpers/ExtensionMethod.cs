using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Globalization;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Helpers
{
    public static class ExtensionMethod
    {
        public static DateTime ConvertMillisecondToDateTimeString(this long? diffMilliseconds, string dateTimeFormat, ILogger logger)
        {
            DateTime result = DateTime.MinValue;
            try
            {
                if (diffMilliseconds != null && diffMilliseconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMilliseconds.Value).ToLocalTime();
                    result = dateTime;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_ConvertMillisecondToDateTimeString", ex);
            }

            return result;
        }

        public static string ToPersianDate(this DateTime date)
        {
            if (date == DateTime.MinValue)
                return null;

            var pc = new PersianCalendar();

            string persianDate =
                pc.GetYear(date).ToString("000#") + "/" +
                pc.GetMonth(date).ToString("0#") + "/" +
                pc.GetDayOfMonth(date).ToString("0#") + " " +
                pc.GetHour(date).ToString("0#") + ":" +
                pc.GetMinute(date).ToString("0#") + ":" +
                pc.GetSecond(date).ToString("0#");

            return persianDate;
        }

        public static bool IsExceded(this long size, long maxSize) => size > maxSize;
    }
}
