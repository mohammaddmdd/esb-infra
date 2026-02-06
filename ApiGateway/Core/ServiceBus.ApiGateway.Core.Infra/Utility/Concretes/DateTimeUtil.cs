using System;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class DateTimeUtil : IDateTimeUtil
    {
        public string GetLongPersianDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();

            string persianDate =
                pc.GetYear(date).ToString("000#") + "/" +
                pc.GetMonth(date).ToString("0#") + "/" +
                pc.GetDayOfMonth(date).ToString("0#") + " " +
                pc.GetHour(date).ToString("0#") + ":" +
                pc.GetMinute(date).ToString("0#");

            return persianDate;
        }

        public string GetShortPersianDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();

            string persianDate =
                pc.GetYear(date).ToString("000#") + "/" +
                pc.GetMonth(date).ToString("0#") + "/" +
                pc.GetDayOfMonth(date).ToString("0#");

            return persianDate;
        }
    }
}