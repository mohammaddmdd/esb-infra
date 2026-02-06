using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.EstelamSales.Convertor
{
    internal class DateTimeConvertor
    {
        public static string UnixTimeStampToDateTime(string unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(long.Parse(unixTimeStamp)).ToLocalTime();
            return dateTime.Date.GetShamsiDateString().AddSlashToDateString() + " " + dateTime.ToString("hh:mm:ss.fff");
        }
        public static long ConvertShamsiDateTimeToTimeStampInMillisecond(string date)
        {
            var Datetime = date.ToDateTimeWithFormat("yyyy/MM/dd HH:mm:ss:FFF");
            var GeorgianDate = date.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss:fff", "yyyy-MM-dd HH:mm:ss:fff").ToDateTimeWithFormat("yyyy-MM-dd HH:mm:ss:fff").AddMilliseconds(Datetime.Millisecond);

            DateTime unixStart = DateTime.SpecifyKind(new DateTime(1970, 1, 1), DateTimeKind.Utc);
            return (long)Math.Floor((GeorgianDate.ToUniversalTime() - unixStart).TotalMilliseconds);
        }
    }
}
