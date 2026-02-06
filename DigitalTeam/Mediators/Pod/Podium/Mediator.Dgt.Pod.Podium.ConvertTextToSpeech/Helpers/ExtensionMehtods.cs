using System.Globalization;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Helpers;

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

}

