using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Globalization;

namespace Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Helpers;

internal static class ExtensionMethods
{
    public static string ToPersianDate(this DateTime? inputDate)
    {
        if (inputDate == DateTime.MinValue || inputDate == null)
            return null;

        DateTime date = (DateTime)inputDate;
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

    public static DateTime? ToDateTime(this long? diffMiliseconds, ILogger logger, string dateTimeFormat)
    {
        DateTime result = DateTime.MinValue;
        try
        {
            if (diffMiliseconds != null && diffMiliseconds != 0)
            {
                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                result = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
            }
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Error_ToSafeStringDateTimeWithoutDefault", ex);
        }
        return result;
    }

    public static bool IsExceded(this long size, int maxSize) => size > maxSize;

}

