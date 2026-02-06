using System.Globalization;
using System;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Extensions
{
    public static class CommonExtensions
    {
        public static string ToPersianDate(this DateTime date)
        {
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
