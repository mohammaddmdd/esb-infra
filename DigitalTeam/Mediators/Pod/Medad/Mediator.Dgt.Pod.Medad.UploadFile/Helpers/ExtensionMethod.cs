using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Globalization;
using System.Text;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Helpers;

public static class ExtensionMethod
{
    public static DateTime? ConvertMillisecondToDateTimeString(this long? diffMilliseconds, ILogger logger)
    {
        DateTime? result = null;
        try
        {
            if (diffMilliseconds != null && diffMilliseconds != 0)
            {
                DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                result = dateTime.AddMilliseconds(diffMilliseconds.Value).ToLocalTime();
            }
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Error_ConvertMillisecondToDateTimeString", ex);
        }

        return result;
    }

    public static DateTime? ConvertToDateTime(this string dateTime, ILogger logger)
    {
        DateTime? result = null;
        try
        {
            if (string.IsNullOrWhiteSpace(dateTime))
                return result;

            result = DateTime.TryParse(dateTime, out DateTime _date) ? _date : null;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Error_ConvertToDateTime", ex);
        }

        return result;
    }

    public static string ToPersianDate(this DateTime? date, ILogger logger)
    {
        string result = null;
        try
        {
            if (date == null)
                return result;

            var pc = new PersianCalendar();

            result =
                pc.GetYear(date.Value).ToString("000#") + "/" +
                pc.GetMonth(date.Value).ToString("0#") + "/" +
                pc.GetDayOfMonth(date.Value).ToString("0#") + " " +
                pc.GetHour(date.Value).ToString("0#") + ":" +
                pc.GetMinute(date.Value).ToString("0#") + ":" +
                pc.GetSecond(date.Value).ToString("0#");
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch("Error_ToPersianDate", ex);
        }

        return result;
    }

    public static string CreateErrorMessage(this List<string> message)
    {
        StringBuilder result = new StringBuilder();

        if (message?.Count() == 1)
            result = result.Append(message.FirstOrDefault().ToSafeString());
        else
        {
            int index = 1;
            message?.ForEach(x => result.Append(string.Concat(index++, "- ", x.ToSafeString(), "  ")));
        }

        return result.ToSafeString();
    }
}