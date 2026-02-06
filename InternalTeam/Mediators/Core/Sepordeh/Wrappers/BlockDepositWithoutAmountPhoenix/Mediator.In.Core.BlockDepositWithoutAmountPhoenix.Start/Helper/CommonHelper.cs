using System;
using System.Globalization;

namespace Mediator.In.Core.BlockDepositWithoutAmountPhoenix.Start.Helper
{
    public static class CommonHelper
    {
        public static string ToPersianDate(this string gregorian)
        {
            if (!DateTime.TryParse(gregorian, out DateTime inputDate))
                return null;

            PersianCalendar pc = new PersianCalendar();
            var year = pc.GetYear(inputDate);
            var month = pc.GetMonth(inputDate);
            var day = pc.GetDayOfMonth(inputDate);
            var hour = pc.GetHour(inputDate);
            var minut = pc.GetMinute(inputDate);
            var secound = pc.GetSecond(inputDate);
            var milliSecound = pc.GetMilliseconds(inputDate);
            return year.ToString("D4") + "/" + month.ToString("D2") + "/" + day.ToString("D2") + "-" + hour + ":" + minut + "." + secound + "." + milliSecound;
        }
    }
}
