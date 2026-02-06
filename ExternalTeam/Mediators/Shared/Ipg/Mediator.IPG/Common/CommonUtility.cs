using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Fanap.IPG.Common.Exceptions;
using System.Web;
using Fanap.IPG.Common.InfoObject;
using Fanap.IPG.Common.IPGApplication;
using Fanap.IPG.Common.Models.Common;
using System.Security.Cryptography.X509Certificates;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.IPG.Shareds;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Fanap.IPG.Common
{
    public static class CommonUtility
    {
        private const decimal Excel2003MaxRowSize = 65536;
        private static XmlDocument _persianCaptionsXmlDoc;
        private static Regex containArabicPersianPattern;
        private static readonly Regex GlobalIranMobilePattern = new Regex(@"^989\d{9}$");
        private static readonly string AllIranMobilePatternStr = @"^(989|9|09)\d{9}$";//todo: should Get regex From Config;
        private static readonly Regex AllIranMobilePattern = new Regex(AllIranMobilePatternStr);
        private static readonly string MciPermanentMobilePatternStr = @"^(989|9|09)[1]\d{8}$";//todo: should Get regex From Config;
        private static readonly Regex PermanentMciMobilePattern = new Regex(MciPermanentMobilePatternStr);

        private static IFanapIpgCommonSetting Settings;

        public static bool ValidateNationalCode(this string input)
        {
            int i;
            if (!int.TryParse(input, out i))
                return false;

            input = input.PadLeft(10, '0');
            var sum = input.Substring(0, 9)
                .Select((a, index) => Math.Abs(int.Parse(a.ToString()) * (index - 10)))
                .Aggregate((a, b) => a + b);

            var controllingData = int.Parse(input.Substring(9, 1));
            var mod = sum % 11;
            var x = mod < 2 ? controllingData == mod : controllingData == 11 - mod;
            return x;
        }

        public static string GetBank(string bankKey)
        {
            return BanksManagement.GetBankByBin(bankKey.ToSafeInt())?.Name;
        }

        public static bool CheckPattern(string str, string pattern)
        {
            var regex = new Regex(pattern);
            return string.IsNullOrEmpty(str) && regex.IsMatch(str);
        }

        public static string GenerateSignDatas(params string[] datas)
        {
            string data = string.Empty;
            for (int i = 0; i < datas.Length; i++)
            {
                data += string.Format("{0}#", datas[i]);
            }
            return data;
        }

        public static bool CheckDepositNum(string depositNum)
        {
            var regex = new Regex(Settings.DepositNumRegex);
            return !string.IsNullOrEmpty(depositNum) && regex.IsMatch(depositNum);
        }

        public static bool CheckAccountNum(string accountNum,string accountNumRegex)
        {
            var regex = new Regex(accountNumRegex);

            return !string.IsNullOrEmpty(accountNum) && regex.IsMatch(accountNum);
        }

        public static bool CheckShebaNum(string shebaNum)
        {
            if (string.IsNullOrEmpty(shebaNum) || shebaNum.Length != 26)
                return false;
            return true;
        }

        public static string ToCardNumDisplayFormat(this string cardNumber)
        {
            string endDigits = "";
            try
            {
                if (cardNumber.Length >= 16)
                    endDigits = $"{cardNumber.Substring(0, 4)}-{cardNumber.Substring(4, 2)}**-****-{cardNumber.Substring(cardNumber.Length - 4, 4)}";
                else
                    throw new LocalException("CardNumber is wrong", MessageText.INVALID_CARD_INFORMATION);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "ToCardNumDisplayFormat");
            }
            return endDigits;
        }

        public static string ToCardNumDisplayFormat(this string[] cardNumberArr)
        {
            string result = "";

            try
            {
                foreach (string cardNumber in cardNumberArr)
                {
                    if (cardNumber.Length >= 16)
                        result += string.Format("{0}-{1}**-****-{2}", cardNumber.Substring(0, 4),
                            cardNumber.Substring(4, 2), cardNumber.Substring((cardNumber.Length - 4), 4)) + ",";
                    else
                        throw new LocalException("CardNumber is wrong", MessageText.INVALID_CARD_INFORMATION);
                }

            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "ToDisplayFormat");
            }

            return result.Substring(0, result.Length - 1);
        }

        /// <summary>
        /// if UnqRefNo is null or empty returns RefNo instead
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static long UnqIsNullOrEmpty(this string left, long right)
        {
            // if UnqRefNo is null or empty returns RefNo instead.
            return string.IsNullOrEmpty(left) || left.ToSafeLong() == 0 ? right.ToSafeLong() : left.ToSafeLong();
        }

        /// <summary>
        /// if UnqRefNo is null or empty returns RefNo instead
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static string UnqIsNullOrEmptyStr(this long left, int right)
        {
            // if UnqRefNo is null or empty returns RefNo instead.
            return left.ToSafeLong() == 0 ? right.ToSafeString() : left.ToSafeString();
        }

        /// <summary>
        /// if UnqRefNo is null or empty returns RefNo instead
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static string UnqIsNullOrEmptyStr(this string left, int right)
        {
            // if UnqRefNo is null or empty returns RefNo instead.
            return left.ToSafeLong() == 0 ? right.ToSafeString() : left.ToSafeString();
        }       
       
        public static string ToLowerString(this bool input)
        {            
            return input.ToString().ToLower();
        }
       
        public static int GetStringCheckSum(this string input) => input.Sum(c => c);
      
        public static int ToSafeInt(this object objNumber)
        {
            var converted = 0;

            if (objNumber != null)
                int.TryParse(objNumber.ToString(), out converted);

            return converted;
        }

        public static long ToSafeInt64(this object objNumber)
        {
            long converted = 0;

            if (objNumber != null)
                long.TryParse(objNumber.ToString(), out converted);

            return converted;
        }

        public static long ToSafeLong(this object objNumber)
        {
            long converted = 0;

            if (objNumber != null)
                long.TryParse(objNumber.ToString(), out converted);

            return converted;
        }

        public static decimal ToSafeDecimal(this object objNumber)
        {
            decimal converted = 0;

            if (objNumber != null)
                Decimal.TryParse(objNumber.ToString(), out converted);

            return converted;
        }
       
        public static string ToSafeQueryAbleOnOutPut<T>(this IQueryable<T> query)
        {
            string queryString = string.Empty;
            try
            {
                queryString = query.AsQueryable().ToSafeString();
            }
            catch (Exception e)
            {
                queryString = "";
            }
            //System.Diagnostics.Trace.TraceInformation(queryString);
            return queryString;
        }

        public static string ReadAppSetting(string appSetting)
        {
            try
            {
                return ConfigurationManager.AppSettings[appSetting];
            }
            catch (Exception e)
            {
                e.Data.Add("appSetting", appSetting);
                StaticLogger.Logger.Error(e, appSetting);
                return "";
            }
        }

        public static string ConvertToPersianDate(object dateEn)
        {
            string result = "";

            try
            {
                DateTime dt = DateTime.Parse(dateEn.ToString());
                result = dt.ToFaDateTimeSimple();
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "RegistrationDate");
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "RegistrationDate");
            }

            return result;
        }     

        public static string ToGString(this string value)
        {
            string result;
            decimal decimalValue = value.ToSafeDecimal();
            if (Math.Truncate(decimalValue) == decimalValue)
                result = string.Format("{0:N0}", decimalValue);
            else
                result = string.Format("{0:N}", decimalValue);
            return result.ToSafeString();
        }

        public static string ToLangGString(this int value)
        {
            string result = string.Format("{0:N0}", value);
            return result.ToLangString();
        }

        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToLangGString(this int value, UiLanguages language)
        {
            string result = string.Format("{0:N0}", value);
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        public static string ToFaGString(this long value)
        {
            string result = string.Format("{0:N0}", value);
            return result.ToLangString();
        }
        
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToLangGString(this long value, UiLanguages language)
        {
            string result = string.Format("{0:N0}", value);
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        public static string ToLangGString(this uint value)
        {
            string result = string.Format("{0:N0}", value);
            return result.ToLangString();
        }
  
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToLangGString(this uint value, UiLanguages language)
        {
            string result = string.Format("{0:N0}", value);
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        public static string ToLangGString(this ulong value)
        {
            string result = string.Format("{0:N0}", value);
            return result.ToLangString();
        }
      
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaGString(this ulong value, UiLanguages language)
        {
            string result = string.Format("{0:N0}", value);
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaGString(this decimal value, UiLanguages language)
        {
            string result;
            if (Math.Truncate(value) == value)
                result = string.Format("{0:N0}", value);
            else
                result = string.Format("{0:N}", value);
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        public static string ToLangGString(this decimal value)
        {
            var result = string.Format(Math.Truncate(value) == value ? "{0:N0}" : "{0:N}", value);
            return result.ToLangString();
        }

        public static string ToLangGString(this string value)
        {
            try
            {
                value = value.Replace(",", "");
                decimal dec = Decimal.Parse(value);
                return dec.ToLangGString();
            }
            catch
            {
                return value;
            }
        }

        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaGString(this string value, UiLanguages language)
        {
            try
            {
                value = value.Replace(",", "");
                decimal dec = Decimal.Parse(value);
                if (language == UiLanguages.Fa)
                {
                    string str = dec.ToLangGString();
                    return str;
                }
                else
                {
                    return dec.ToFaGString(language);
                }
            }
            catch
            {
                return value;
            }
        }

        public static string ToLangString(this int value)
        {
            string result = value.ToString();
            return result.ToLangString();
        }

        public static string ToSafeLangString(this int value)
        {
            string result = value.ToString();
            return result.ToSafeString().ToLangString();
        }
  
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaString(this int value, UiLanguages language)
        {
            string result = value.ToString();
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        public static string ToLangString(this long value)
        {
            string result = value.ToString();
            return result.ToLangString();
        }
   
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaString(this long value, UiLanguages language)
        {
            string result = value.ToString();
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        public static string ToLangString(this decimal value)
        {
            string result = value.ToString();
            return result.ToLangString();
        }
      
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaString(this decimal value, UiLanguages language)
        {
            string result = value.ToString();
            return (language == UiLanguages.Fa ? result.ToLangString() : result.ToFaString(language));
      
        }
    
        public static string ToLangString(this uint value)
        {
            string result = value.ToString();
            return result.ToLangString();
        }
       
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaString(this uint value, UiLanguages language)
        {
            string result = value.ToString();
            return (language == UiLanguages.Fa ? result.ToLangString() : result);
        }

        public static string ToLangString(this ulong value)
        {
            string result = value.ToString();
            return result.ToLangString();
        }
      
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>   
        public static string ToFaString(this ulong value, UiLanguages language)
        {
            string result = value.ToString();
            return (language == UiLanguages.Fa ? result.ToLangString() : result);

        }
      
        public static string ToFaString(this bool value)
        {
            string result = "";
            if (value)
                result = "موفق";
            else
                result = "نا موفق";
            return result;
        }

        public static string ToLangString(this object value)
        {
            var result = "";
            if (GetCurrentUiLanguage() == UiLanguages.Fa)
            {
                // 1728 , 1584                
                if (value == null || string.IsNullOrEmpty(value.ToSafeString())) return result;

                var resChar = value.ToSafeString().ToCharArray();
                foreach (var item in resChar)
                {
                    if (item >= '0' && item <= '9')
                        result += (char)(item + 1728); //digitMapingTable[(resChar[i] - '0')];
                    else
                        result += item;
                }

            }
            else
                result = value.ToSafeString();

            return result;
        }
       
        /// <summary>
        /// an Overlaod which create dependecy on language
        /// </summary>
        /// <param name="value"></param>
        /// <param name="langauge"></param>
        /// <returns>return persian text or latin text</returns>
        public static string ToFaString(this string value, UiLanguages language)
        {
            string result = "";
            if (language == UiLanguages.Fa)
            {
                // 1728 , 1584                
                if (value != null && !string.IsNullOrEmpty(value))
                {
                    char[] resChar = value.ToCharArray();
                    for (int i = 0; i < resChar.Length; i++)
                    {
                        if (resChar[i] >= '0' && resChar[i] <= '9')
                            result += (char)(resChar[i] + 1728); //digitMapingTable[(resChar[i] - '0')];
                        else
                            result += resChar[i];
                    }
                }

            }
            else
            {
                result = value.ToString();
            }
            return result;
        }

        public static string ToString(this bool input)
        {
            return input.ToString().ToLower();
        }

        private static readonly PersianCalendar _persianAssistante = new PersianCalendar();

        public static string ToFaDate(this DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(dt).ToString("0#");
            }
            return result;
        }

        public static IJsonActionResult IsValidDateRange(string startDate, string endDate, int dayLimitation = 0, int monthLimitation = 0)
        {
            IJsonActionResult result;
            try
            {
                var startDateAsDateTime = startDate.ToEnDateTime();
                Boolean endDateTimeHasTime;
                var endDateAsDateTime = endDate.ToEnDateTime(out endDateTimeHasTime);

                if (startDateAsDateTime == DateTime.MinValue || endDateAsDateTime == DateTime.MinValue)
                    throw new LocalException("Bad date format", Messages.InvalidDatetime);

                if (!endDateTimeHasTime)
                    endDateAsDateTime = new DateTime(endDateAsDateTime.Year, endDateAsDateTime.Month, endDateAsDateTime.Day, 23, 59, 59);

                if (startDateAsDateTime > endDateAsDateTime)
                    throw new LocalException("fromDate is bigger than endDate", Messages.EndDateShouldBeGreaterThanStartDate);


                if (dayLimitation != 0)
                    if (endDateAsDateTime.Subtract(startDateAsDateTime).Days > dayLimitation)
                        throw new LocalException("Day limitation exceeded.", Messages.OutOfDate.FormatString(dayLimitation, "روز"));

                if (monthLimitation != 0)
                    if (startDateAsDateTime.AddMonths(monthLimitation) < endDateAsDateTime)
                        throw new LocalException("Month limitation exceeded.", Messages.OutOfDate.FormatString(monthLimitation, "ماه"));


                result = new JsonActionResult { IsSuccess = true, IPGMessage = Messages.SuccessResult };
            }
            catch (LocalException ex)
            {
                result = new JsonActionResult { IsSuccess = false, IPGMessage = ex.IPGMessage };
                ex.Data.Add("startDate", startDate);
                ex.Data.Add("endDate", endDate);
                StaticLogger.Logger.Warning(ex, ex.Message);
            }
            catch (Exception ex)
            {
                result = new JsonActionResult { IsSuccess = false, IPGMessage = Messages.UnknownError };
                ex.Data.Add("startDate", startDate);
                ex.Data.Add("endDate", endDate);
                StaticLogger.Logger.Error(ex, ex.Message);
            }

            return result;
        }

        public static DateTime ToEnDateTime(this string inputDateTime, bool setMaxTimeIfNotExists = false)
        {
            bool hasTime;

            var result = inputDateTime.ToEnDateTime(out hasTime);
            if (!hasTime && setMaxTimeIfNotExists)
                result = new DateTime(result.Year, result.Month, result.Day, 23, 59, 59);

            return result;
        }
      
        private static DateTime ToEnDateTime(this string inputDateTime, out bool hasTime)
        {
            DateTime result;
            hasTime = false;
            try
            {
                if (string.IsNullOrWhiteSpace(inputDateTime))
                    throw new LocalException("dateTime is empty", Messages.InvalidDatetime);

                string date;
                string time;
                inputDateTime = inputDateTime.Trim();

                switch (inputDateTime.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries).Length)
                {
                    case 2:
                        date = inputDateTime.Split(' ')[0];
                        time = inputDateTime.Split(' ')[1];
                        hasTime = true;
                        break;
                    case 1:
                        StaticLogger.Logger.Information($"There is no space in the input: {inputDateTime}. Time will be considered as 00:00:00");
                        time = "00:00:00";
                        date = inputDateTime;
                        hasTime = false;
                        break;
                    default:
                        throw new LocalException("dateTime is empty", Messages.InvalidDatetime);
                }

                if (time.Split(':').Length < 2 || date.Split('-').Length < 3 && date.Split('/').Length < 3)
                    throw new LocalException("dateTime is empty", Messages.InvalidDatetime);

                var dateSeprator = date.Contains('/') ? '/' : '-';

                var splittedDateArray = date.Split(dateSeprator).ToList();



                var year = int.Parse(splittedDateArray[0]);

                if (year.ToString().Length < 4)
                    throw new LocalException("bad year format", Messages.InvalidDatetime);


                var month = int.Parse(splittedDateArray[1]);
                var day = int.Parse(splittedDateArray[2]);



                var splittedTimeArray = time.Split(':').ToList();
                var hour = int.Parse(splittedTimeArray[0]);
                var minute = int.Parse(splittedTimeArray[1]);
                int sec = 0;
                int miliSecond = 0;
                if (splittedTimeArray.Count == 3)
                {
                    sec = int.Parse(splittedTimeArray[2].Split(new[] { "." }, StringSplitOptions.RemoveEmptyEntries)[0]);
                    miliSecond = 0;

                    if (splittedTimeArray[2].Split('.').Length > 1)
                        miliSecond = splittedTimeArray[2].Split('.')[1].ToSafeInt();
                }
                result = _persianAssistante.ToDateTime(year, month, day, hour, minute, sec, miliSecond);
            }
            catch (LocalException ex)
            {
                ex.Data.Add("InputDate", inputDateTime);
                StaticLogger.Logger.Warning(ex,ex.Message);
                result = DateTime.MinValue;
            }
            catch (Exception ex)
            {
                ex.Data.Add("InputDate", inputDateTime);
                StaticLogger.Logger.Error(ex, ex.Message);
                result = DateTime.MinValue;
            }
            return result;
        }

        public static string ToFaDateTime(this DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(dt).ToString("0#");
                result += " ";
                result += _persianAssistante.GetHour(dt).ToString("0#") + ":";
                result += _persianAssistante.GetMinute(dt).ToString("0#") + ":";
                result += _persianAssistante.GetSecond(dt).ToString("0#");

            }
            return result;
        }

        /// <summary>
        /// time part is without seconds only with hh:mm
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string ToFaDateTimeSimple(this DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(dt).ToString("0#");
                result += " ";
                result += _persianAssistante.GetHour(dt).ToString("0#") + ":";
                result += _persianAssistante.GetMinute(dt).ToString("0#");
            }
            return result;
        }

        public static string ConvertToFaDateTime(DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(dt).ToString("0#");
                result += " ";
                result += _persianAssistante.GetHour(dt).ToString("0#") + ":";
                result += _persianAssistante.GetMinute(dt).ToString("0#") + ":";
                result += _persianAssistante.GetSecond(dt).ToString("0#");

            }
            return result;
        }

        public static DateTime ToEnDate(this string value)
        {
            try
            {
                int temp2 = 0;
                int year = int.Parse(value.Substring(0, temp2 = value.IndexOf("/", 0)));
                int tempindex = temp2 + 1;
                int month = int.Parse(value.Substring(tempindex, (temp2 = value.IndexOf("/", tempindex)) - tempindex));
                tempindex = temp2 + 1;
                int day = int.Parse(value.Substring(tempindex, value.Length - tempindex));

                return _persianAssistante.ToDateTime(year, month, day, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "To En Date Function");
                return DateTime.MinValue;
            }
        }

        public static DateTime ToEnDateTime(string date, string time)
        {
            try
            {
                int temp2 = 0;
                int year = int.Parse(date.Substring(0, temp2 = date.IndexOf("/", 0)));
                int tempindex = temp2 + 1;
                int month =
                    int.Parse(date.Substring(tempindex, (temp2 = date.IndexOf("/", tempindex)) - tempindex));
                tempindex = temp2 + 1;
                int day = int.Parse(date.Substring(tempindex, date.Length - tempindex));

                int hour = int.Parse(time.Substring(0, temp2 = time.IndexOf(":", 0)));
                tempindex = temp2 + 1;
                int minute =
                    int.Parse(time.Substring(tempindex, (temp2 = time.IndexOf(":", tempindex)) - tempindex));
                tempindex = temp2 + 1;
                int second = int.Parse(time.Substring(tempindex, time.Length - tempindex));
                return _persianAssistante.ToDateTime(year, month, day, hour, minute, second, 0);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "To En DateTime Function");
                return DateTime.MinValue;
            }
        }

        public static string ShowWithDirection(this string value)
        {
            return "<span dir=\"" + GetCurrentUiDirection() + "\">" + value + "</span>";
        }

        public static string ShowRTL(this string value)
        {
            return "<span dir=\"rtl\">" + value + "</span>";
        }

        public static string ShowLTR(this string value)
        {
            return "<span dir=\"ltr\">" + value + "</span>";
        }

        public static string ShowLTRText(string value)
        {
            return "<span dir=\"ltr\">" + value + "</span>";
        }

        private static bool IsMsoNumberColumn(DataColumn column)
        {
            return Settings.MsoNumberColumnList.Split(',')
                .Any(s => string.Equals(s, column.ColumnName, StringComparison.CurrentCultureIgnoreCase));
        }

        public static void RemoveColumns(this DataTable source, List<string> exclusionList)
        {
            StaticLogger.Logger.Information("try to RemoveColumns from source DataTable");

            try
            {
                var clonedDT = source.Copy();

                foreach (DataColumn column in clonedDT.Columns)
                    foreach (string exclusionField in exclusionList)
                    {
                        if (column.ColumnName.ToLower() == exclusionField.ToLower())
                        {
                            var tobeDeletedColumn = source.Columns[column.ColumnName];
                            source.Columns.Remove(tobeDeletedColumn);
                        }
                    }
            }
            catch (Exception ex)
            {
                ex.Data.Add("exclusionList", exclusionList);
                StaticLogger.Logger.Error(ex, "RemoveColumns");
            }

            StaticLogger.Logger.Information("End of RemoveColumns.");
        }

        public static string GetEnumDescription<T>(string name)
        {
            StaticLogger.Logger.Information("Try to GetEnumDescription");
            string result = "";
            try
            {
                MemberInfo memberInfo = typeof(T).GetMembers().SingleOrDefault(a => Equals(a.Name.ToLower(), name.ToLower()));

                if (memberInfo != null)
                {
                    var descAttribute = (DescriptionAttribute)memberInfo.GetCustomAttributes(typeof(DescriptionAttribute), false).FirstOrDefault();
                    var engDescAttribute = (AttrExtension.EnglishDescriptionAttribute)memberInfo.GetCustomAttributes(typeof(AttrExtension.EnglishDescriptionAttribute), false).FirstOrDefault();

                    if (Thread.CurrentThread.CurrentUICulture.ToString() == "fa-IR")
                    {
                        if (descAttribute == null) throw new LocalException("Enum does not have description", MessageText.UNKNOWN_ERROR, "type of enum", typeof(T).Name);
                        result = descAttribute.Description;
                    }
                    else
                    {
                        if (engDescAttribute == null) throw new LocalException("Enum does not have description", MessageText.UNKNOWN_ERROR, "type of enum", typeof(T).Name);
                        result = engDescAttribute.Value;
                    }
                }
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "GetEnumDescription");
            }
            catch (Exception ex)
            {
                ex.Data.Add("name", name);
                StaticLogger.Logger.Error(ex, "GetEnumDescription");
            }

            StaticLogger.Logger.Information("End of GetEnumDescription");
            return result;
        }

        public static string GetEnumDescriptionFromInstance(Enum value)
        {
            //StaticLogger.Logger.Information("Try to GetEnumDescription2");
            string result = "";
            try
            {
                FieldInfo fi = value.GetType().GetField(value.ToString());

                DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attributes != null && attributes.Length > 0)
                    return attributes[0].Description;
                else
                    return value.ToString();
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "GetEnumDescription2");
            }
            catch (Exception ex)
            {
                ex.Data.Add("value", value);
                StaticLogger.Logger.Error(ex, "GetEnumDescription2");
            }

            StaticLogger.Logger.Information("End of GetEnumDescription2");
            return result;
        }

        public static string GetPayaDescByCode(short? statusCode)
        {
            string result = "";

            try
            {
                if (statusCode != null)
                    result = GetEnumDescription<PayaStatus>(((PayaStatus)statusCode).ToString());
            }
            catch (Exception e)
            {
                StaticLogger.Logger.Warning(e, "GetPayaDescByCode");
            }

            return result;
        }

        public static T DeserializeObject<T>(string xml)
        {
            try
            {
                xml = xml.Replace(" xmlns=\"http://fanap.com/response-schema.xsd\"", "");
                XmlSerializer xs = new XmlSerializer(typeof(T));
                MemoryStream memoryStream = new MemoryStream(UTF8StringToByteArray(xml));
                return (T)xs.Deserialize(memoryStream);
            }
            catch (Exception ex)
            {
                ex.Data.Add("xmlMessage", xml);
                throw;
            }
        }

        public static byte[] UTF8StringToByteArray(string str)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            byte[] buffer = encoding.GetBytes(str);
            return buffer;
        }

        public static string GetLogActivityTypeDesc(LogActivityType activityType)
        {
            switch (activityType)
            {
                case LogActivityType.UnKnown:
                    return "نامشخص";

                case LogActivityType.RegisterInvoice:
                    return "اتصال به درگاه پرداخت";

                case LogActivityType.VerifyPayment:
                    return "تایید خرید";

                case LogActivityType.DoRefund:
                    return "برگشت از خرید";

                case LogActivityType.CheckTransactionResult:
                    return "چک کردن نتیجه تراکنش";

                //case LogActivityType.RegisterBillInvoice:
                //    return "پرداخت قبض";

                case LogActivityType.GetSubpaymentsResult:
                    return "دریافت نتیجه ریزپرداخت ها";

                case LogActivityType.UpdateInvoiceSubpayment:
                    return "به روز رسانی ریز پرداخت ها";

                case LogActivityType.DoPayment:
                    return "انجام تراکنش خرید";

            }
            return "";
        }

        public static string GetLogActivityTypeDesc(int activityType)
        {
            switch (activityType)
            {
                case (int)LogActivityType.UnKnown:
                    return "نامشخص";

                case (int)LogActivityType.RegisterInvoice:
                    return "اتصال به درگاه پرداخت";

                case (int)LogActivityType.VerifyPayment:
                    return "تایید خرید";

                case (int)LogActivityType.DoRefund:
                    return "برگشت از خرید";

                case (int)LogActivityType.CheckTransactionResult:
                    return "چک کردن نتیجه تراکنش";

                //case LogActivityType.RegisterBillInvoice:
                //    return "پرداخت قبض";

                case (int)LogActivityType.GetSubpaymentsResult:
                    return "دریافت نتیجه ریزپرداخت ها";

                case (int)LogActivityType.UpdateInvoiceSubpayment:
                    return "به روز رسانی ریز پرداخت ها";

                case (int)LogActivityType.DoPayment:
                    return "انجام تراکنش خرید";
            }
            return "";
        }

        public static string GetchargeCompanyName(string company, int language = 1)
        {
            string result = string.Empty;
            switch ((ShaparakChargeCompany)int.Parse(company))
            {
                case ShaparakChargeCompany.Irancell:
                    result = (UiLanguages)language == UiLanguages.Fa ? "ایرانسل" : "IranCell";
                    break;
                case ShaparakChargeCompany.Mci:
                    result = (UiLanguages)language == UiLanguages.Fa ? "همراه اول" : "Hamrahe Aval";
                    break;
                case ShaparakChargeCompany.Rightel:
                    result = (UiLanguages)language == UiLanguages.Fa ? "رایتل" : "RighTel";
                    break;
                case ShaparakChargeCompany.Taliya:
                    result = (UiLanguages)language == UiLanguages.Fa ? "تالیا" : "Talia";
                    break;
                case ShaparakChargeCompany.External:
                    result = (UiLanguages)language == UiLanguages.Fa ? "زین" : "Zain";
                    break;
            }
            return result;
        }

        public static string ToSeparatedStr(this string[] source, string separator = ",")
        {
            return string.Join(separator, source);
        }

        public static string ToEncryptedSeparatedStr(this string[] source, string separator = ",", string TDESKey="")
        {
            string[] result = new string[source.Length];

            for (int index = 0; index < source.Length; index++)
                result[index] = source[index].Encrypt3DES(TDESKey);

            return string.Join(separator, result);
        }

        public static string ToEncryptedSeparatedStr(this string[] source, string TDESKey)
        {
            string[] result = new string[source.Length];

            for (int index = 0; index < source.Length; index++)
                result[index] = source[index].Encrypt3DES(TDESKey);

            return string.Join(",", result);
        }

        //public static string ToDecryptedSeparatedStr(this string[] source, string separator = ",")
        //{
        //    string[] result = new string[source.Length];

        //    for (int index = 0; index < source.Length; index++)
        //        result[index] = source[index].Decrypt3DES();

        //    return string.Join(separator, result);
        //}

        public static string ToSeparatedStr(this int[] source, string separator = ",")
        {
            var strArray = Array.ConvertAll(source, a => a.ToString());
            return string.Join(separator, strArray);
        }

        public static string ConvertObjectToXML(object obj)
        {
            string result = "";

            StringWriter writer = new StringWriter();
            writer.Write("");

            try
            {
                StaticLogger.Logger.Information("Try to ConvertObjectToXML");
                XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
                xmlSerializer.Serialize(writer, obj);
                result = writer.ToString();
            }
            catch (Exception ex)
            {
                ex.Data.Add("obj", obj.ToSafeString());
                StaticLogger.Logger.Error(ex, "ConvertObjectToXML");
            }

            StaticLogger.Logger.Information(string.Format("ConvertObjectToXML finished and result is:{0}", result));
            return result;
        }

        public static string ConvertUniCodeNumber(this string inputText)
        {
            string result = "";
            try
            {
                StaticLogger.Logger.Information(string.Format("ConvertUniCodeNumber is start input string:{0}", inputText));
                for (int i = 0; i < inputText.Length; i++)
                {
                    if (char.IsDigit(inputText[i])) result += char.GetNumericValue(inputText, i);
                    else result += inputText[i].ToString();
                }
            }
            catch (Exception ex)
            {
                ex.Data.Add("InputText", inputText);
                StaticLogger.Logger.Error(ex, "ConvertUniCodeNumber");
            }

            StaticLogger.Logger.Information(string.Format("ConvertUniCodeNumber finished input string:{0} and result is:{1}", inputText, result));
            return result;
        }

        public static string GetServiceProvider(string billID)
        {
            int serviceProviderID = billID.ToCharArray()[billID.Length - 2] - '0';
            string serviceProvider = "";
            switch ((BillOrganization)serviceProviderID)
            {
                case BillOrganization.WaterBC:
                    serviceProvider = "شرکت آب و فاضلاب";
                    break;
                case BillOrganization.PowerBC:
                    serviceProvider = "شرکت برق";
                    break;
                case BillOrganization.GasBC:
                    serviceProvider = "شرکت گاز";
                    break;
                case BillOrganization.TelBC:
                    serviceProvider = "شرکت مخابرات";
                    break;
                case BillOrganization.MobileBC:
                    serviceProvider = "تلفن همراه";
                    break;
                case BillOrganization.MunicipalityBC:
                case BillOrganization.MunicipalityBC7:
                    serviceProvider = "شهرداری";
                    break;
                case BillOrganization.Goverment:
                    serviceProvider = "مالیات";
                    break;
                case BillOrganization.Unkown:
                    serviceProvider = "نامشخص";
                    break;
                case BillOrganization.Undefined:
                    serviceProvider = "سایر";
                    break;
            }
            return serviceProvider;
        }

        public static bool IsMobileNumber(this string mobileNumber)
        {
            if (string.IsNullOrEmpty(mobileNumber))
                return false;
            if (mobileNumber.Length < 10)
                return false;

            Regex regex = new Regex(@"^((09)|9)[0-9][0-9]\d{7}$");
            return regex.IsMatch(mobileNumber);
        }

        public static T ToEnum<T>(this string strEnum)
        {
            T t = default(T);
            try
            {
                t = (T)Enum.Parse(typeof(T), strEnum);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "Class: Utility, Method: ToEnum cannot cast the strEnum = " + strEnum + " To Enum ");
            }
            return t;
        }

        public static string Sign(string data, string containerName)
        {
            StaticLogger.Logger.Information(string.Format("Try to Sign. data:{0} , containerName:{1}", data, containerName));
            CspParameters cs = new CspParameters();
            cs.KeyContainerName = containerName;
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(cs);
            byte[] signMain = rsa.SignData(Encoding.UTF8.GetBytes(data), new SHA1CryptoServiceProvider());
            string sign = Convert.ToBase64String(signMain);
            return sign;
        }

        public static byte[] DecryptData(string data, string containerName)
        {
            CspParameters cs = new CspParameters();
            cs.KeyContainerName = containerName;
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(cs);
            byte[] bytes = Convert.FromBase64String(data);
            //byte[] signMain = rsa.SignData(Encoding.UTF8.GetBytes(data), new SHA1CryptoServiceProvider());
            byte[] decryptedBytes = rsa.Decrypt(bytes, false);
            return decryptedBytes;
        }

        public static BankType BankDetector()
        {
            var bankType = Settings.BankType.ToSafeString().ToLower();
            var currenntBank = BankType.Pasargad;

            if (bankType == BankType.Pasargad.ToSafeString().ToLower())
            {
                currenntBank = BankType.Pasargad;
            }
            else if (bankType == BankType.Taavon.ToSafeString().ToLower())
            {
                currenntBank = BankType.Taavon;
            }
            else if (bankType == BankType.Tourism.ToSafeString().ToLower())
            {
                currenntBank = BankType.Tourism;
            }
            else if (bankType == BankType.Resalat.ToSafeString().ToLower())
            {
                currenntBank = BankType.Resalat;
            }
            else if (bankType == BankType.Ghavamin.ToSafeString().ToLower())
            {
                currenntBank = BankType.Ghavamin;
            }
            else if (bankType == BankType.Sepah.ToSafeString().ToLower())
            {
                currenntBank = BankType.Sepah;
            }
            else if (bankType == BankType.Psp.ToSafeString().ToLower())
            {
            }
            return currenntBank;

        }      

        //public static string ToParsedMaskedCardNumber(this string cardNumber)
        //{
        //    var result = "";

        //    try
        //    {
        //        if (string.IsNullOrEmpty(cardNumber))
        //            result = "";
        //        else if (cardNumber.Contains("****"))
        //            result = cardNumber;
        //        else if (cardNumber.Length <= 16)
        //            result = cardNumber.ToCardNumDisplayFormat();
        //        else
        //            result = Cryptography.DecryptTDES(cardNumber).ToCardNumDisplayFormat();

        //    }
        //    catch (Exception ex)
        //    {
        //        StaticLogger.Logger.Error(ex,ex.Message);
        //    }
        //    return result;
        //}

        //public static string ToFaLTRParsedMaskedCardNumber(this string cardNumber)
        //{
        //    var result = "";

        //    try
        //    {
        //        if (string.IsNullOrEmpty(cardNumber))
        //            result = "";

        //        else if (cardNumber.Contains("*"))
        //            result = cardNumber.ToLangString();
        //        else if (cardNumber.Length < 20)
        //            result = cardNumber.ToCardNumDisplayFormat().ToLangString().ShowLTR();
        //        else
        //            result = Cryptography.DecryptTDES(cardNumber).ToCardNumDisplayFormat().ToLangString().ShowLTR();

        //    }
        //    catch (Exception ex)
        //    {
        //        StaticLogger.Logger.Error(ex,ex.Message);
        //    }
        //    return result;
        //}

        public static string GetCompanyName(int compCode)
        {
            switch (compCode)
            {
                case (int)ChargeCompany.MciTopup:
                    return "همراه اول";

                case (int)ChargeCompany.IrancellTopup:
                    return "ایرانسل";

                case (int)ChargeCompany.RightelTopup:
                    return "رایتل";
            }

            return "";
        }

        public static string ToFaLTRMaskedString(this string cardNumber)
        {
            string result = "";

            try
            {
                result = cardNumber.ToLangString().ToCardNumDisplayFormat().ShowLTR();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return result;
        }

        public static string ToFaLTRString(this string cardNumber)
        {
            string result = "";

            try
            {
                result = cardNumber.ToLangString().ShowLTR();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }

            return result;
        }

        public static string RemoveValueFromJsonStr(this string input, string replacement)
        {
            try
            {
                var regString = $@"""{replacement}""(\s*):[^"",]*?}}";
                input = new Regex(regString, RegexOptions.IgnoreCase).Replace(input, "\"" + replacement + "\":\"***\"}");

                regString = $@"""{replacement}""(\s*):[^""}}]*?,";
                input = new Regex(regString, RegexOptions.IgnoreCase).Replace(input, "\"" + replacement + "\":\"***\",");

                regString = $@"""{replacement}""(\s*):(\s*)""[^}},]*?""";
                input = new Regex(regString, RegexOptions.IgnoreCase).Replace(input, "\"" + replacement + "\":\"***\"");
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return input;
        }

        public static string MaskForbiddenValues(this string input)
        {

            try
            {
                input = input.RemoveValueFromJsonStr("password");
                input = input.RemoveValueFromJsonStr("pin");
                input = input.RemoveValueFromJsonStr("pin2");
                input = input.RemoveValueFromJsonStr("cvv2");
                input = input.RemoveValueFromJsonStr("expiryYear");
                input = input.RemoveValueFromJsonStr("expiryMonth");
                input = input.RemoveValueFromJsonStr("expYear");
                input = input.RemoveValueFromJsonStr("expMonth");
                input = input.RemoveValueFromJsonStr("ExpireYear");
                input = input.RemoveValueFromJsonStr("ExpireMonth");


                var regex = new Regex(@"\d{16,20}");
                var matches = regex.Matches(input);

                return matches.Cast<object>().Aggregate(input, (current, item) => current.Replace(item.ToSafeString(), item.ToSafeString().ToCardNumDisplayFormat()));
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return input;
        }

        public static string RemoveCardInfoFromJson(this string input)
        {
            string res = "";
            try
            {
                input = input.MaskForbiddenValues().Replace(" ", "");
                var array = input.Split(',');

                res = array.Where(a => !a.ToLower().Contains("exiryyear") &&
                                       !a.ToLower().Contains("expirymonth") &&
                                       !a.ToLower().Contains("expiremonth") &&
                                       !a.ToLower().Contains("expireyear") &&
                                       !a.ToLower().Contains("expyear") &&
                                       !a.ToLower().Contains("expmonth") &&
                                       !a.ToLower().Contains("pin2") &&
                                       !a.ToLower().Contains("cardpassword") &&
                                       !a.ToLower().Contains("password") &&
                                       !a.ToLower().Contains("cvv2")).Aggregate((a, b) => a + "," + b);

            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return res;
        }

        public static string ToSHA512(string src)
        {
            byte[] pass = Encoding.UTF8.GetBytes(src);
            var encoder = new SHA512CryptoServiceProvider();
            byte[] result = encoder.ComputeHash(pass);
            string dest = Cryptography.ByteArrayToHexString(result);
            encoder.Clear();
            return dest;
        }

        public static string ToHash512(this string cardNumber)
        {
            string result = string.Empty;

            try
            {
                result = ToSHA512(cardNumber);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return result;
        }

        public static string[] ToHashedCardNumberList(this string[] cardNumberList)
        {
            string[] hashedCardNumberList = new string[cardNumberList.Length];

            for (int i = 0; i < cardNumberList.Length; i++)
                hashedCardNumberList[i] = cardNumberList[i].ToHash512();
            return hashedCardNumberList;
        }

        public static string ToSHA256(string src)
        {
            byte[] pass = Encoding.UTF8.GetBytes(src);
            var encoder = new SHA256CryptoServiceProvider();
            byte[] result = encoder.ComputeHash(pass);
            string dest = Cryptography.ByteArrayToHexString(result);
            encoder.Clear();
            return dest;
        }

        public static string ToHash256(this string cardNumber)
        {
            string result = string.Empty;

            try
            {
                result = ToSHA256(cardNumber);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            return result;
        }

        public static int ToEnNumber(this string farsiNumber)
        {
            farsiNumber = farsiNumber.Replace('\u06f0', '0');
            farsiNumber = farsiNumber.Replace('\u06f1', '1');
            farsiNumber = farsiNumber.Replace('\u06f2', '2');
            farsiNumber = farsiNumber.Replace('\u06f3', '3');
            farsiNumber = farsiNumber.Replace('\u06f4', '4');
            farsiNumber = farsiNumber.Replace('\u06f5', '5');
            farsiNumber = farsiNumber.Replace('\u06f6', '6');
            farsiNumber = farsiNumber.Replace('\u06f7', '7');
            farsiNumber = farsiNumber.Replace('\u06f8', '8');
            farsiNumber = farsiNumber.Replace('\u06f9', '9');

            return farsiNumber.ToSafeInt();
        }

        public static string ToEnNumberString(this string farsiNumber)
        {
            farsiNumber = farsiNumber.Replace('\u06f0', '0');
            farsiNumber = farsiNumber.Replace('\u06f1', '1');
            farsiNumber = farsiNumber.Replace('\u06f2', '2');
            farsiNumber = farsiNumber.Replace('\u06f3', '3');
            farsiNumber = farsiNumber.Replace('\u06f4', '4');
            farsiNumber = farsiNumber.Replace('\u06f5', '5');
            farsiNumber = farsiNumber.Replace('\u06f6', '6');
            farsiNumber = farsiNumber.Replace('\u06f7', '7');
            farsiNumber = farsiNumber.Replace('\u06f8', '8');
            farsiNumber = farsiNumber.Replace('\u06f9', '9');

            return farsiNumber;
        }

        public static DateTime FromUnixTime(this long unixTimeInMillisec)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return epoch.AddMilliseconds(unixTimeInMillisec);
        }

        public static long ToUnixTimeMillisec(this DateTime date)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return Convert.ToInt64((date - epoch).TotalMilliseconds);
        }

        public static actionResult MakePostRequestFromServer(string url, NameValueCollection formData, NameValueCollection additionalHeaders = null)
        {
            actionResult ar = new actionResult() { result = false };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

            try
            {
                byte[] textArray = Encoding.UTF8.GetBytes(GetContentByteArray(formData.AsKVP()));
                request.Method = "POST";
                if (additionalHeaders != null)
                    request.Headers.Add(additionalHeaders);
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = textArray.Length;
                request.GetRequestStream().Write(textArray, 0, textArray.Length);
                WebResponse webRes = request.GetResponse();
                HttpWebResponse response = (HttpWebResponse)webRes;

                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    ar.resultMessage = reader.ReadToEnd();
                ar.result = true;

            }
            catch (WebException ex)
            {
                var respString = "";
                using (WebResponse response = ex.Response)
                {
                    HttpWebResponse httpResponse = (HttpWebResponse)response;
                    Console.WriteLine("Error code: {0}", httpResponse?.StatusCode);
                    using (Stream data = response.GetResponseStream())
                    using (var reader = new StreamReader(data))
                        respString = reader.ReadToEnd();
                }
                ar.resultMessage = respString;

            }
            catch (Exception ex)
            {
                ar.resultMessage = ex.ToString();
            }


            return ar;
        }

        public static string MakePostRequestFromServer(string url, string rawPostBodyData)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Timeout = 300000;
            byte[] textArray = Encoding.UTF8.GetBytes(rawPostBodyData);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = textArray.Length;
            using (var stream = request.GetRequestStream())
                stream.Write(textArray, 0, textArray.Length);
            var response = (HttpWebResponse)request.GetResponse();
            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            return responseString;
        }

        public static string PretifyJson(string input)
        {
            if (string.IsNullOrEmpty(input)) input = "";
            var res = input.Replace(",", ", ");
            return res;
        }

        public static string GetContentByteArray(IEnumerable<KeyValuePair<string, string>> nameValueCollection)
        {
            if (nameValueCollection == null)
                throw new ArgumentNullException(nameof(nameValueCollection));
            StringBuilder stringBuilder = new StringBuilder();
            foreach (KeyValuePair<string, string> nameValue in nameValueCollection)
            {
                if (stringBuilder.Length > 0)
                    stringBuilder.Append('&');
                stringBuilder.Append(EncodeForFormKv(nameValue.Key));
                stringBuilder.Append('=');
                stringBuilder.Append(EncodeForFormKv(nameValue.Value));
            }
            return stringBuilder.ToString();
        }

        private static string EncodeForFormKv(string data)
        {
            if (string.IsNullOrEmpty(data))
                return string.Empty;
            return Uri.EscapeDataString(data).Replace("%20", "+");
        }

        public static Uri AddToQueryStringCollection(this Uri uri, string name, string value)
        {
            var httpValueCollection = HttpUtility.ParseQueryString(uri.Query);

            httpValueCollection.Remove(name);
            httpValueCollection.Add(name, value);

            var ub = new UriBuilder(uri);
            ub.Query = httpValueCollection.ToString();

            return ub.Uri;
        }

        public static string ToAccountNumDisplayFormat(this string accountNum)
        {
            string endDigits = "";
            try
            {
                string[] accNumArry = accountNum.Split('.');
                if (accNumArry.Length >= 3)
                {
                    if (accNumArry.Length == 3)
                        endDigits = string.Format("{0}.****.{1}", accNumArry[0], accNumArry[2]);
                    else
                    {
                        endDigits = string.Format("{0}.{1}.****.{2}", accNumArry[0], accNumArry[1], accNumArry[3]);
                    }
                }
                else
                {
                    if (Settings.BankType.ToLower() == "sepah")
                    {
                        if (accountNum.ToSafeString().Length > 2)
                        {
                            endDigits = accountNum.ToSafeString().Substring(0, accountNum.ToSafeString().Length / 2) +
                                        "*****";
                        }
                        else endDigits = "****";
                    }
                    else
                        throw new LocalException("AccountNumber is wrong", MessageText.INVALID_DEPOSITNUMBER, "accountNumber", accountNum);
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "ToDisplayFormat");
            }
            return endDigits;
        }

        public static T GetEnumValueFromDescription<T>(string description)
        {
            var type = typeof(T);
            if (!type.IsEnum) throw new InvalidOperationException();
            foreach (var field in type.GetFields())
            {
                var attribute = Attribute.GetCustomAttribute(field,
                    typeof(DescriptionAttribute)) as DescriptionAttribute;
                if (attribute != null)
                {
                    if (attribute.Description == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name == description)
                        return (T)field.GetValue(null);
                }
            }
            throw new ArgumentException("Not found.", "description");
        }

        public static string RefineResultObjXml(this string xml)
        {
            return xml.Replace("True", "1").Replace("False", "0");
        }

        public static string GetSwitchTerminalName(SwitchTerminalType terminalType)
        {
            string terminalName = "";
            switch (terminalType)
            {
                case SwitchTerminalType.Internet:
                    terminalName = "اینترنت";
                    break;
                case SwitchTerminalType.Mobile:
                    terminalName = "موبایل";
                    break;
                case SwitchTerminalType.Telephone:
                    terminalName = "تلفن";
                    break;
                case SwitchTerminalType.Pos:
                    terminalName = "پايانه فروش";
                    break;
                case SwitchTerminalType.ATM:
                    terminalName = "خودپرداز";
                    break;
                case SwitchTerminalType.PinPad:
                    terminalName = "پايانه شعب";
                    break;
            }
            return terminalName;
        }

        public static object GetPropValue(object src, string propName)
        {
            return src.GetType().GetProperty(propName).GetValue(src, null);
        }
        public static void Set(this UiLanguages language)
        {
            Thread.CurrentThread.CurrentUICulture = language == UiLanguages.Fa ?
                CultureInfo.CreateSpecificCulture("fa-IR") :
                CultureInfo.CreateSpecificCulture("en-US");
        }
        public static UiLanguages GetCurrentUiLanguage()
        {
            return Thread.CurrentThread.CurrentUICulture.ToString() == "en-US" ? UiLanguages.En : UiLanguages.Fa;
        }
        public static string GetCurrentUiDirection()
        {
            return Thread.CurrentThread.CurrentUICulture.ToString() == "en-US" ? "ltr" : "rtl";
        }
        public static bool AreWeInIpgDevMachines()
        {
            try
            {
                List<string> ipgIps = new List<string> { "10.20.10.14", "10.20.10.25", "10.20.10.89", "10.20.10.23", "10.20.10.74", "10.20.10.66", "10.20.10.73" };
                List<string> ipgMachineNames = new List<string> { "MOHEBI10", "MASIR10", "ASADOLLAHPOR10", "MASALI10", "BAGHBAN12", "ABIDI10", "SHOKOHI10" };

                //ipgIps.Contains(HttpContext.Current.Request.Url.Host) ||
                return (Environment.UserDomainName == "DOTIN" && ipgMachineNames.Contains(Environment.MachineName));
            }
            catch
            {
                return false;
            }
        }
        public static bool CustomCertificateValidation(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error)
        {
            return true;
        }

        public static string GetTermStatus(this bool enabled)
        {
            if (enabled.ToSafeBool() == false)
                return "غیرفعال";

            return "فعال";
        }
        public static string GetState(this bool enabled)
        {
            if (enabled.ToSafeBool() == false)
                return "ناموفق";

            return "موفق";
        }

        public static void ClearCaptions(this DataColumnCollection columns)
        {
            foreach (DataColumn column in columns)
                column.Caption = "";
        }

        public class Field
        {
            public string FieldName { get; set; }
            public Type FieldType { get; set; }
        }

        public static IJsonActionResult CallRestApi(System.Net.Http.HttpRequestMessage requestMessage)
        {
            var client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            var result = new JsonActionResult();

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls;
                client.Timeout = new TimeSpan(0, 0, 0, 0, 100000);

                var response = client.SendAsync(requestMessage).Result;
                result.ResultData = response.Content.ReadAsStringAsync().Result;
                result.IsSuccess = response.IsSuccessStatusCode;

            }
            catch (LocalException ex)
            {
                result.IsSuccess = false;
                result.IPGMessage = ex.IPGMessage;

                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (TimeoutException ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
                throw new TimeoutException();
            }
            catch (Exception ex)
            {
                result.IPGMessage = Messages.UnknownError;
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            StaticLogger.Logger.Information($"RestCall finished. resultData:{result.ResultData.ToSafeString().MaskForbiddenValues()}");
            return result;
        }

        public static string AesDecrypt(string data, string key)
        {
            StaticLogger.Logger.Information(" BEG OF AesDecrypt data = ##" + data + "##");
            var toDecryptArry = Convert.FromBase64String(data);
            var keyArry = Convert.FromBase64String(key);
            var aes = new AesCryptoServiceProvider
            {
                Key = keyArry,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.ISO10126
            };
            var cTransform = aes.CreateDecryptor();
            var decrypted = cTransform.TransformFinalBlock(toDecryptArry, 0, toDecryptArry.Length);
            var ut8String = Encoding.UTF8.GetString(decrypted);
            return ut8String;
        }

        /// <summary>
        /// اگر کلیدی از قبل وجود داشته باشد بعد از افزودن  یک پسوند  رندوم به نام به کالکشن اضافه میشود
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void SafeAdd(this IDictionary dic, string key, object value)
        {
            if (dic.Contains(key))
                dic.Add(key + DateTimeHiRes.GenerateSmallTicks(), value);
            else
                dic.Add(key, value);
        }

        public static Boolean CheckCardNumberOnUi(string cardNumber)
        {
            bool result = false;

            if (cardNumber.Length != 16)
                result = false;

            int sum = 0;
            int m = 2;
            int cardLen = cardNumber.Length;
            for (int i = cardLen - 2; i >= 0; i--)
            {
                var aa = cardNumber[i].ToSafeString().ToSafeInt();
                sum += (cardNumber[i].ToSafeInt() * m) > 9 ? (cardNumber[i].ToSafeInt() * m) - 9 : (cardNumber[i].ToSafeInt() * m);
                m = (m == 2) ? 1 : 2;
            }
            var modula = sum % 10;
            var checkDigit = cardNumber[cardLen - 1].ToSafeInt();
            result = (((modula == 0) ? 0 : 10 - modula) == checkDigit);
            return result;
        }

        public static bool IsShebaValid(string sheba)
        {
            try
            {
                if (string.IsNullOrEmpty(sheba)) return false;
                string shebaToTest = sheba;
                if (sheba.StartsWith("IR", true, CultureInfo.InvariantCulture))
                    shebaToTest = "1827" + sheba.Substring(2, sheba.Length - 2);

                decimal temp;
                bool result = decimal.TryParse(shebaToTest.Substring(6) + shebaToTest.Substring(0, 6), out temp);
                if (result)
                    result = temp % 97 == 1;

                bool lenghtNotValid = sheba.Length != 26 || sheba.Substring(0, 2) != "IR" ||
                                      !IsNumeric(sheba.Substring(2));

                return result && !lenghtNotValid;
            }
            catch (Exception ex)
            {
                throw new LocalException("IsShebaValid has error", Messages.InvalidIBAN, " ex.Message", ex.Message);
            }

        }

        public static bool IsNumeric(string strToCheck)
        {
            Regex pattern = new Regex("[^0-9]");
            return !pattern.IsMatch(strToCheck);
        }

        public static bool IsIranMobileNumber(string mobileNumber)
        {
            return CheckMobileNumber(mobileNumber, MobileCompany.AllIranMobile);
        }

        public static bool CheckMobileNumber(string mobileNumber, MobileCompany mobileCompany)
        {
            bool isValid = false;
            if (String.IsNullOrEmpty(mobileNumber)) return false;

            switch (mobileCompany)
            {
                case MobileCompany.AllIranMobile:
                    isValid = AllIranMobilePattern.IsMatch(mobileNumber);
                    break;
                case MobileCompany.PermanentMci:
                    isValid = PermanentMciMobilePattern.IsMatch(mobileNumber);
                    break;
                case MobileCompany.GlobalIranMobile:
                    isValid = GlobalIranMobilePattern.IsMatch(mobileNumber);
                    break;
                default:
                    break;
            }

            return isValid;
        }

        public static string ToStandardTime(string time)
        {
            try
            {
                string returnTime = "";
                string format = "HH:mm:ss:fffffff";

                if (time == "0")
                {
                    returnTime = "00:00:00.000";
                }
                else
                {
                    returnTime =
                        DateTime.ParseExact(time.PadRight(format.Length, '0'), format, CultureInfo.InvariantCulture).
                            ToString("HH:mm:ss.fffffff");
                }
                return returnTime;
            }
            catch (Exception ex)
            {
                throw new LocalException("Error in ToStandardTime() function.", "InvalidFormat",
                    "فرمت تاریخ وارد شده نامعتبر است.", "Time", time);
            }
        }

        public static string GetBankCodeInSheba(string sheba, ActionType action)
        {
            try
            {
                string shebaToTest = sheba;
                if (sheba.StartsWith("IR", true, CultureInfo.InvariantCulture))
                    shebaToTest = "1827" + sheba.Substring(2, sheba.Length - 2);
                return shebaToTest.Substring(6, 1) == "0" ? shebaToTest.Substring(7, 2) : shebaToTest.Substring(6, 3);
            }
            catch (Exception ex)
            {
                throw new LocalException("GetBankCodeInSheba has error", Messages.InvalidIBAN, "action", action.ToString());
            }

        }

        public static string ToEnGString(this decimal value)
        {
            string result;
            if (Math.Truncate(value) == value)
                result = string.Format("{0:N0}", value);
            else
                result = string.Format("{0:N}", value);
            return result.ToEnString();
        }

        public static string ToEnString(this string value)
        {
            //Convert Numbers from utf-8 to ascii
            if (value == null) return "";

            string result = "";
            char[] faDigit = value.ToCharArray();
            char[] enDigit = new char[faDigit.Length];
            if (value.Length != 0)
            {
                // 1728  is '0' - 40 in farsi unicode
                for (int c = 0; c < faDigit.Length; c++)
                {
                    if (faDigit[c] == 47)
                    {
                        enDigit[c] = (char)46;
                        result += enDigit[c];
                        continue;
                    }
                    enDigit[c] = (faDigit[c] > 1728) ? (char)(faDigit[c] - 1728) : faDigit[c];
                    result += enDigit[c];
                }
            }
            return result;
        }

        public static byte[] HexStringToByteArray(String hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }
    }


    public static class HttpExtensions
    {
        public static Uri AddQuery(this Uri uri, string name, string value)
        {
            var httpValueCollection = HttpUtility.ParseQueryString(uri.Query);

            httpValueCollection.Remove(name);
            httpValueCollection.Add(name, value);

            var ub = new UriBuilder(uri);
            ub.Query = httpValueCollection.ToString();

            return ub.Uri;
        }

        public static IEnumerable<KeyValuePair<string, string>> AsKVP(this NameValueCollection source)
        {
            return source.AllKeys.SelectMany(source.GetValues, (k, v) => new KeyValuePair<string, string>(k, v));
        }

        public static NameValueCollection CloneNVC(this NameValueCollection source)
        {
            var collection = new NameValueCollection();

            foreach (var key in source.AsKVP())
            {
                if (!string.IsNullOrEmpty(key.Value))
                    collection.Add(key.Key, key.Value);
            }
            return collection;
            //return source.AllKeys.SelectMany(source.GetValues,(k, v) => new KeyValuePair<string, string>(k, v));
        }
    }

    public class InvoiceDetail
    {
        public string InvoiceUID { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string TimeStamp { get; set; }
        public string Amount { get; set; }
        public string RedirectAddress { get; set; }
        public string MerchantName { get; set; }
        public string MerchantEnName { get; set; }
        public string MerchantCode { get; set; }
        public string TerminalCode { get; set; }
        public string Sign { get; set; }
        public string Action { get; set; }
        public string SubPaymentList { get; set; } = "";
        public DateTime CreateDate { get; set; }
        public string Phone { get; set; }
        public string ChargeCompany { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string BillServiceProvider { get; set; }
        public string Email { get; set; }
        public string BillList { get; set; }
        public string IrPrRecord { get; set; }
        public string WebSiteUrl { get; set; }
        public string CardSerial { get; set; }
        public string MultiPaymentData { get; set; }
        public string OcpInstallmentList { get; set; }
        public string OcpPrimaryAmount { get; set; }
        public string DocDescription { get; set; }
        public string Mobile { get; set; }
        public byte ReceiptCountDownTime { get; set; }
        public string GetInvoiceUID { get; set; }
        public string PIDN { get; set; }
        public string SelectedLanguage { get; set; }
        public string TopupNumber { get; set; }
        public string MerchantsCardNumber { get; set; }
        public string MerchantsMaskedCardNumber { get; set; }
    }

    public static class DataContextExtensions
    {
        public class ChangedItems<T>
        {
            public ChangedItems(T current, T original)
            {
                this.Current = current;
                this.Original = original;
            }

            public T Current { get; set; }
            public T Original { get; set; }
        }

        public static bool AreTablesTheSame(DataTable tbl1, DataTable tbl2)
        {
            if (tbl1.Rows.Count != tbl2.Rows.Count || tbl1.Columns.Count != tbl2.Columns.Count)
                return false;

            for (int i = 0; i < tbl1.Rows.Count; i++)
            {
                for (int c = 0; c < tbl1.Columns.Count; c++)
                {
                    if (!Equals(tbl1.Rows[i][c], tbl2.Rows[i][c]))
                        return false;
                }
            }
            return true;
        }
    }

    public static class SessionExtenstions
    {
        /// <summary>
        /// helper class for Session with expiration time.
        /// </summary>
        public class ExpSession
        {
            public string Name { get; set; }
            public DateTime ExpirationTime { get; set; }
            public object Value { get; set; }

        }

        /// <summary>
        /// Get clear card number from clear card or encrypted card number
        /// </summary>
        /// <param name="cardNumber">Encrypted or clear card number</param>
        /// <returns></returns>
        //public static string ToParsedCardNumber(this string cardNumber)
        //{
        //    var result = "";

        //    try
        //    {
        //        if (string.IsNullOrEmpty(cardNumber))
        //            result = "";
        //        else if (cardNumber.Length <= 16)
        //            result = cardNumber;
        //        else
        //            result = Cryptography.DecryptTDES(cardNumber);

        //    }
        //    catch (Exception ex)
        //    {
        //        StaticLogger.Logger.Error(ex,ex.Message);
        //    }
        //    return result;
        //}

        public static string CorrectMobileNumberFormat(this string mobileNumber)
        {
            StaticLogger.Logger.Information(string.Format("Try to CorrectMobileNumberFormat mobile : {0}", mobileNumber));
            string correctedMobileNumber = string.Empty;
            try
            {
                if (mobileNumber[0].ToSafeString() == "0" && mobileNumber[1].ToSafeString() == "0")//Equals if(mobileNumber.StartsWith("0098"))
                {
                    var regex = new Regex(Regex.Escape("0098"));
                    correctedMobileNumber = regex.Replace(mobileNumber, "", 1);
                }
                else if (mobileNumber[0].ToSafeString() == "0")
                    correctedMobileNumber = mobileNumber.Substring(1, (mobileNumber.Length - 1));
                else if (mobileNumber[0].ToSafeString() == "+")
                    correctedMobileNumber = mobileNumber.Replace("+98", "");
                else if (mobileNumber[0].ToSafeString() == "9" && mobileNumber[1].ToSafeString() == "8" && mobileNumber.Length == 12)
                {
                    var regex = new Regex(Regex.Escape("98"));
                    correctedMobileNumber = regex.Replace(mobileNumber, "", 1);
                }
                else
                    correctedMobileNumber = mobileNumber;
                if (correctedMobileNumber.Length != 10)
                {
                    correctedMobileNumber = "";
                    StaticLogger.Logger.Warning("mobile number was not valid");
                }
            }
            catch (Exception ex)
            {
                ex.Data.Add("Mobile", mobileNumber);
                correctedMobileNumber = "";
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            return correctedMobileNumber;
        }

        /// <summary>
        /// check if all 10 character are digits , so even all zero are accepted
        /// </summary>
        /// <param name="mobileNumber"></param>
        /// <returns></returns>
        public static bool IsPhoneNumberValid(this string mobileNumber)
        {
            StaticLogger.Logger.Information($"Try to IsPhoneNumberNumeric mobile : {mobileNumber}");
            string correctedMobileNumber = string.Empty;
            try
            {
                correctedMobileNumber = mobileNumber.Replace(" ", "");
                if (!Regex.IsMatch(correctedMobileNumber, "[\\d]{10}")) // or even more stricter check Regex.Match(number, @"^(\+[0-9]{9})$").Success;
                {
                    StaticLogger.Logger.Warning($"mobile number is invalid and has at least one alphabet character. correctedMobileNumber: {correctedMobileNumber} ");
                    correctedMobileNumber = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ex.Data.Add("Mobile", mobileNumber);
                correctedMobileNumber = string.Empty;
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            return correctedMobileNumber != string.Empty;
        }


        public static bool ValidateTopupNumberFormat(this string topupNumber)
        {
            StaticLogger.Logger.Information($"Try to ValidateTopupNumberFormat topupNumber : {topupNumber}");
            bool result = false;

            try
            {
                if (topupNumber[0].ToSafeString() == "0" && topupNumber[1].ToSafeString() == "0") //Equals if(mobileNumber.StartsWith("0098"))
                    throw new LocalException("topupNumber started with 00", Messages.InvalidData);

                if (topupNumber[0].ToSafeString() == "+")
                    throw new LocalException("topupNumber started with +", Messages.InvalidData);

                if (topupNumber[0].ToSafeString() == "9" && topupNumber[1].ToSafeString() == "8" && topupNumber.Length == 12)
                    throw new LocalException("topupNumber started with 98", Messages.InvalidData);

                if (topupNumber.Length != 10 && topupNumber.Length != 11)
                    throw new LocalException("topupNumber length is not valid", Messages.InvalidData);

                result = true;
            }
            catch (LocalException ex)
            {
                ex.Data.Add("topupNumber", topupNumber);
                result = false;
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                ex.Data.Add("Mobile", topupNumber);
                StaticLogger.Logger.Error(ex,ex.Message);
            }

            return result;
        }


    }

    public class HttpsManager
    {
        public static bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
    }

    public class AttrExtension
    {
        public sealed class EnglishDescriptionAttribute : Attribute
        {
            public EnglishDescriptionAttribute(string value)
            {
                this.Value = value;
            }

            public string Value { get; }
        }
    }
}
