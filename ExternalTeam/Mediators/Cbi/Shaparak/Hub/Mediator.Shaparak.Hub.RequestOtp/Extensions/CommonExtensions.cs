using System;
namespace Mediator.Shaparak.Hub.RequestOtp.Extensions
{
    public static class CommonExtensions
    {
        public static DateTime ToDateTime(this long unixTimeStamp)
        {
            var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }
    }
}
