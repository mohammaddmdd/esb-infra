using System.Globalization;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Extensions
{
    public static class CommonExtensions
    {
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

    }
}
