using System;
using System.Globalization;
using Fanap.IPG.Common;

namespace IPG.CommonLibrary
{
    public class DateConverter
    {
        private static readonly PersianCalendar _persianAssistante = new PersianCalendar();

        public static string GetNewPersianDate(DateTime currentTime, PeriodType periodType, int periodValue)
        {
            string result = "";
            DateTime dtNewDate = DateTime.MinValue;
            if (!currentTime.Equals(DateTime.MinValue))
            {
                switch (periodType)
                {
                    case PeriodType.Monthly:
                        dtNewDate = _persianAssistante.AddMonths(currentTime, periodValue);
                        break;
                    case PeriodType.Weekly:
                        dtNewDate = _persianAssistante.AddWeeks(currentTime, periodValue);
                        break;
                    case PeriodType.Daily:
                        dtNewDate = _persianAssistante.AddDays(currentTime, periodValue);
                        break;
                }
                result = ConvertToPersianDate(dtNewDate);
            }
            return result;
        }

        public static string ConvertToPersianDate(DateTime date)
        {
            string result = string.Empty;
            if (!date.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(date).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(date).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(date).ToString("0#");
            }

            return result;
        }

        public static string ConvertToPersianDateTime(DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(dt).ToString("0#");
                result += " - ";
                result += dt.ToShortTimeString();
            }
            return result;
        }

        public static DateTime ConvertToGregorianDate(string persianDate)
        {
            try
            {
                int temp2, tempindex;
                int year = int.Parse(persianDate.Substring(0, temp2 = persianDate.IndexOf("/", 0)));
                tempindex = temp2 + 1;
                int month = int.Parse(persianDate.Substring(tempindex, (temp2 = persianDate.IndexOf("/", tempindex)) - tempindex));
                tempindex = temp2 + 1;
                int day = int.Parse(persianDate.Substring(tempindex, persianDate.Length - tempindex));
                return _persianAssistante.ToDateTime(year, month, day, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {                
                return DateTime.MinValue;
            }
        }

        public static int GetJalaliMonthDifference(DateTime startdate, DateTime endDate)
        {
            try
            {
                int result = -1;

                if (!startdate.Equals(DateTime.MinValue) && !endDate.Equals(DateTime.MinValue))
                {
                    int sYear, sMonth, sDay, eYear, eMonth, eDay;
                    GetJalaliDateParts(ConvertToPersianDate(startdate), out sYear, out sMonth, out sDay);
                    GetJalaliDateParts(ConvertToPersianDate(endDate), out eYear, out eMonth, out eDay);

                    //Calculate Difference between 2 jalili month
                    if (eMonth > sMonth)
                        result = (((eYear - sYear) * 12) + (eMonth - sMonth));
                    else if (eMonth < sMonth)
                        result = (((eYear - sYear) * 12) - (sMonth - eMonth));
                    else if (eMonth == sMonth)
                        result = (eYear - sYear) * 12;
                }
                return result;
            }
            catch
            {
                return -1;
            }
        }

        public static void GetJalaliDateParts(string persianDate, out int year, out int month, out int day)
        {
            try
            {
                int temp2, tempindex;
                year = int.Parse(persianDate.Substring(0, temp2 = persianDate.IndexOf("/", 0)));
                tempindex = temp2 + 1;
                month = int.Parse(persianDate.Substring(tempindex, (temp2 = persianDate.IndexOf("/", tempindex)) - tempindex));
                tempindex = temp2 + 1;
                day = int.Parse(persianDate.Substring(tempindex, persianDate.Length - tempindex));
            }
            catch (Exception ex)
            {                
                throw;
            }
        }

        public static DateTime GetStartDate(DateTime endDate, PeriodType periodType)
        {
            DateTime result = endDate;
            switch (periodType)
            {
                case PeriodType.Daily:
                    result = new DateTime(endDate.Year, endDate.Month, endDate.Day);
                    break;
                case PeriodType.Weekly:
                    int dayOfWeek = ((int)endDate.DayOfWeek + 1) % 7;
                    result = endDate.AddDays(-dayOfWeek).Date;

                    break;
                case PeriodType.Monthly:
                    string persian = _persianAssistante.GetYear(endDate).ToString("000#") + "/";
                    persian += _persianAssistante.GetMonth(endDate).ToString("0#") + "/";
                    persian += "01";
                    result = ConvertToGregorianDate(persian);
                    break;
            }
            return result;
        }

        public static DateTime GetFirstDateOfMonth(DateTime currentDate)
        {
            DateTime result = currentDate;

            string persian = _persianAssistante.GetYear(currentDate).ToString("000#") + "/";
            persian += _persianAssistante.GetMonth(currentDate).ToString("0#") + "/";
            persian += "01";
            result = ConvertToGregorianDate(persian);
            return result;
        }        
    }
}
