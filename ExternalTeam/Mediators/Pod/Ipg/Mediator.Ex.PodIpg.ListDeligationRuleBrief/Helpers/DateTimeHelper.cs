using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Helpers
{
    public class DateTimeHelper
    {
        private readonly DateTime _dateTime;
        private PersianCalendar _persianCalendar;
        public static DateTimeHelper Now => new DateTimeHelper(DateTime.Now);
        private PersianCalendar PersianCalendar
        {
            get
            {
                if (_persianCalendar != null) return _persianCalendar;
                _persianCalendar = new PersianCalendar();
                return _persianCalendar;
            }
        }
        public int Year
        {
            get
            {
                if (_dateTime <= DateTime.MinValue) return DateTime.MinValue.Year;
                return PersianCalendar.GetYear(_dateTime);
            }
        }
        public int Month
        {
            get
            {
                if (_dateTime <= DateTime.MinValue) return DateTime.MinValue.Month;
                return PersianCalendar.GetMonth(_dateTime);
            }
        }
        public int Day
        {
            get
            {
                if (_dateTime <= DateTime.MinValue) return DateTime.MinValue.Day;
                return PersianCalendar.GetDayOfMonth(_dateTime);
            }
        }
        public int Hour
        {
            get
            {
                if (_dateTime <= DateTime.MinValue) return 12;
                return PersianCalendar.GetHour(_dateTime);
            }
        }
        public int Minute
        {
            get
            {
                if (_dateTime <= DateTime.MinValue) return 0;
                return PersianCalendar.GetMinute(_dateTime);
            }
        }
        public int Second
        {
            get
            {
                if (_dateTime <= DateTime.MinValue) return 0;
                return PersianCalendar.GetSecond(_dateTime);
            }
        }
        public int Millisecond
        {
            get
            {
                if (_dateTime <= DateTime.MinValue) return 0;
                return (int)PersianCalendar.GetMilliseconds(_dateTime);
            }
        }

        public DateTimeHelper(int persianYear, int persianMonth, int persianDay, int hour, int minute, int second)
        {
            _dateTime = PersianCalendar.ToDateTime(persianYear, persianMonth, persianDay, hour, minute, second, 0);
        }

        public DateTimeHelper(int persianYear, int persianMonth, int persianDay, int hour, int minute)
        {
            _dateTime = PersianCalendar.ToDateTime(persianYear, persianMonth, persianDay, hour, minute, 0, 0);
        }

        public DateTimeHelper(DateTime? dateTime)
        {
            if (!dateTime.HasValue)
            {
                _dateTime = DateTime.MinValue;
                return;
            }
            _dateTime = dateTime.Value;
        }

        private DateTimeHelper(DateTime dateTime)
        {
            _dateTime = dateTime;
        }

        public static DateTimeHelper Parselong(string PersianDate)
        {
            try
            {
                PersianDate = Regex.Replace(PersianDate, @"[^\d]", string.Empty);
                if (PersianDate.ToString().Length != 14)
                    throw new InvalidCastException("Numeric persian date must have a format like 13990230124050.");

                var isNumeric = long.TryParse(PersianDate, out long numericPersianDateTime);
                if (isNumeric)
                {
                    var year = numericPersianDateTime / 10000000000;
                    var month = numericPersianDateTime / 100000000 % 100;
                    var day = numericPersianDateTime / 1000000 % 100;
                    var hour = numericPersianDateTime / 10000 % 100;
                    var minute = numericPersianDateTime / 100 % 100;
                    var second = numericPersianDateTime % 100;

                    return new DateTimeHelper((int)year, (int)month, (int)day, (int)hour, (int)minute, (int)second);
                }
                else
                    throw new InvalidCastException("Numeric persian date must have a format like 13990230124050.");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DateTimeHelper ParseMinute(string PersianDate)
        {
            try
            {
                PersianDate = Regex.Replace(PersianDate, @"[^\d]", string.Empty);
                if (PersianDate.ToString().Length != 12)
                    throw new InvalidCastException("Numeric persian date must have a format like 139902301240.");

                var isNumeric = long.TryParse(PersianDate, out long numericPersianDateTime);
                if (isNumeric)
                {
                    var year = numericPersianDateTime / 100000000;
                    var month = numericPersianDateTime / 1000000 % 100;
                    var day = numericPersianDateTime / 10000 % 100;
                    var hour = numericPersianDateTime / 100 % 100;
                    var minute = numericPersianDateTime % 100;

                    return new DateTimeHelper((int)year, (int)month, (int)day, (int)hour, (int)minute);
                }
                else
                    throw new InvalidCastException("Numeric persian date must have a format like 139902301240.");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool TryParse(string persianDateTimeInString, out DateTimeHelper result)
        {
            if (string.IsNullOrEmpty(persianDateTimeInString))
            {
                result = null;
                return false;
            }
            try
            {
                persianDateTimeInString = Regex.Replace(persianDateTimeInString, @"[^\d]", string.Empty);
                if (persianDateTimeInString.ToString().Length == 12)
                {
                    result = ParseMinute(persianDateTimeInString);
                    return true;
                }
                else if (persianDateTimeInString.ToString().Length == 14)
                {
                    result = Parselong(persianDateTimeInString);
                    return true;
                }
                else
                    throw new InvalidCastException("Numeric persian date must have a format like 139902153012 or 13990230124050.");
            }
            catch
            {
                result = null;
                return false;
            }
        }
    }
}
