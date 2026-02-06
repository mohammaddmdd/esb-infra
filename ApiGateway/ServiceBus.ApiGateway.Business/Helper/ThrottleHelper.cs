using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Globalization;

namespace ServiceBus.ApiGateway.Business.Helper
{
    public static class ThrottleHelper
    {
        public const string ThrottleMatch = "Throttle:*";

        public static (string RulePeriodType, int Date) SplitThrottleKey(this string key)
        {
            (string RulePeriodType, int Date) result = (null, 0);

            try
            {
                result.RulePeriodType = key.Split('-')[1];
                result.Date = key.Split('-')[2].ToSafeInt();
                return result;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"Exception Split Throttle Key: {key}.");
                return (null, 0);
            }
        }

        public static int GenerateThrottleDate(string rulePeriodType)
        {
            PersianCalendar pc = new PersianCalendar();
            var date = DateTime.Now;
            int period = 0;

            switch (rulePeriodType)
            {
                case "Daily":
                    period = (pc.GetYear(date).ToString("000#") + pc.GetMonth(date).ToString("0#")
                            + pc.GetDayOfMonth(date).ToString("0#")).ToSafeInt();
                    break;

                case "Weekly":
                    if (pc.GetMonth(date).ToString("0#") != "01" ||
                        pc.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Saturday).ToString("0#") != "01")
                    {
                        period = (pc.GetYear(date).ToString("000#")
                                + pc.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Saturday).ToString("0#")).ToSafeInt();
                    }
                    else
                    {
                        var dayOfWeek = pc.GetDayOfWeek(date) == DayOfWeek.Saturday ? 1 : ((int)pc.GetDayOfWeek(date)) + 2;
                        if (dayOfWeek == pc.GetDayOfMonth(date))
                            period = (pc.GetYear(date).ToString("000#") + "01").ToSafeInt();
                        else
                            period = (pc.GetYear(date.AddYears(-1)).ToString("000#") + "53").ToSafeInt();
                    }
                    break;
                case "Monthly":
                    period = (pc.GetYear(date).ToString("000#") + pc.GetMonth(date).ToString("0#")).ToSafeInt();
                    break;
            }

            return period;
        }

    }
}
