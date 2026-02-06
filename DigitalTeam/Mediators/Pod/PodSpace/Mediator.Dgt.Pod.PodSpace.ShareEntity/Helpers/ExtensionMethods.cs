using Mediator.Dgt.Pod.PodSpace.ShareEntity.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Globalization;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Helpers;

public static class ExtensionMethods
{
    public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds, ILogger logger, string dateTimeFormat)
    {
        string result = null;
        try
        {
            if (diffMiliseconds != null && diffMiliseconds != 0)
            {
                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
            }
        }
        catch (Exception ex)
        {
            result = null;
            logger.MediatorOutFlowCatch("Error_ToSafeStringDateTimeWithoutDefault", ex);
        }
        return result;
    }

    public static DateTime ToSafeDateTime(this long? diffMiliseconds, ILogger logger, string dateTimeFormat)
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

    public static long ConvertDateTimeToTimeStamp(this DateTime dateTime, string dateTimeFormat, ILogger logger)
    {
        long result = 0;
        try
        {
            DateTime unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            TimeSpan timeSpan = dateTime.ToUniversalTime() - unixEpoch;

            result = (long)timeSpan.TotalMilliseconds;

        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Error_ConvertDateTimeStringToTimeStamp", ex);
        }

        return result;
    }


    public static DateTime? ToDateTime(this string persianDate, string fieldName, ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(persianDate))
            return null;

        try
        {
            DateTime englishDateTime = DateTime.ParseExact(
                persianDate,
                ConstVariables.InputDateTimeFormat,
                new CultureInfo("fa-IR"),
                DateTimeStyles.None
            );

            PersianCalendar pc = new PersianCalendar();
            int year = pc.GetYear(englishDateTime);
            int month = pc.GetMonth(englishDateTime);
            int day = pc.GetDayOfMonth(englishDateTime);
            int hour = pc.GetHour(englishDateTime);
            int minute = pc.GetMinute(englishDateTime);
            int second = pc.GetSecond(englishDateTime);
            return new DateTime(year, month, day, hour, minute, second, pc);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            var errorItems = new List<ErrorItem>() { new ErrorItem { Code = 1038, ParamName = fieldName, ParamPath = fieldName } };
            throw new MediatorException("Invalid request.", 1038, errorItems);
        }
    }


}
