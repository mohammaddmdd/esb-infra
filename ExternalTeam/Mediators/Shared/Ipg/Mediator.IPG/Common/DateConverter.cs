using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common
{
  public class DateConverter
    {
        private static readonly PersianCalendar _persianAssistante = new PersianCalendar();

        public static string GetNewPersianDate(DateTime currentTime, int periodType, int periodValue)
        {
            string result = "";
            DateTime dtNewDate = DateTime.MinValue;
            if (!currentTime.Equals(DateTime.MinValue))
            {
                switch (periodType)
                {
                    case 30:
                        dtNewDate = _persianAssistante.AddMonths(currentTime, periodValue);
                        break;
                    case 7:
                        dtNewDate = _persianAssistante.AddWeeks(currentTime, periodValue);
                        break;
                    case 1:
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
				StaticLogger.Logger.Error(ex, ex.Message);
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
				StaticLogger.Logger.Error(ex, "");
                throw;
            }
        }

        public static DateTime GetStartDate(DateTime endDate, int periodType)
        {
            DateTime result = endDate;
            switch (periodType)
            {
                case 1:
                    result = new DateTime(endDate.Year, endDate.Month, endDate.Day);
                    break;
                case 7:
                    int dayOfWeek = ((int)endDate.DayOfWeek + 1) % 7;
                    result = endDate.AddDays(-dayOfWeek).Date;

                    break;
                case 30:
                    string persian = _persianAssistante.GetYear(endDate).ToString("000#") + "/";
                    persian += _persianAssistante.GetMonth(endDate).ToString("0#") + "/";
                    persian += "01";
                    result = ConvertToGregorianDate(persian);
                    break;
            }
            return result;
        }       
    }
}
