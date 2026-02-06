using System;
using System.Globalization;

namespace Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Helpers
{
    public static class DateHelper
    {
        public static DateTime ToDateTime(this string persianDate)
        {
            var dateParams = persianDate.Split('/');
            var year = int.Parse(dateParams[0]);
            var month = int.Parse(dateParams[1]);
            var day = int.Parse(dateParams[2]);
            return new DateTime(year, month, day, new PersianCalendar());
        }
    }
}