using System;
using System.Globalization;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Post.AccuratePosition.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Post.AccuratePosition.Helpers
{
    public class CommonHelper
    {
        public static TimeSpan ConvertExpTimePatternToTimeSpan(string expireTime, ILogger logger)
        {
            try
            {
                logger.MediatorOutFlowData($"ConvertExpTimePatternToTimeSpan. expireTime is:{expireTime}");

                var items = expireTime.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                int year = 0, month = 0, week = 0, day = 0, hour = 0, minute = 0, second = 0, millisecond = 0;

                foreach (var item in items)
                {
                    if (item.EndsWith("y"))
                        year = item.Replace("y", "").ToSafeInt();
                    else if (item.EndsWith("M"))
                        month = item.Replace("M", "").ToSafeInt();
                    else if (item.EndsWith("W"))
                        week = item.Replace("W", "").ToSafeInt();
                    else if (item.EndsWith("d"))
                        day = item.Replace("d", "").ToSafeInt();
                    else if (item.EndsWith("H"))
                        hour = item.Replace("H", "").ToSafeInt();
                    else if (item.EndsWith("m"))
                        minute = item.Replace("m", "").ToSafeInt();
                    else if (item.EndsWith("ms"))
                        millisecond = item.Replace("ms", "").ToSafeInt();
                    else if (item.EndsWith("s"))
                        second = item.Replace("s", "").ToSafeInt();
                    else
                        throw new MediatorException("IncorrectExpTimePattern", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>()
                        {
                            new ErrorItemWithValue()
                            {
                                Code = (int)RsCodeType.InvalidValue,
                                ParamName = MediatorConst.ExpireTime,
                                ParamPath = MediatorConst.Headers,
                                Values = new List<object>() { expireTime }
                            }
                        });
                }

                return new TimeSpan((year * 365) + (month * 30) + (week * 7) + day, hour, minute, second, millisecond);
            }
            catch (Exception ex)
            {
                logger.LogWarning("ConvertExpTimePatternToTimeSpanExc", ex);
                throw;
            }
        }

        public static string GetLongPersianDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();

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
