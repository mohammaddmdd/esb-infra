using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Extensions
{
    public static class CommonExtensions
    {
        public static string ToSafeDateTime(this double? diffMiliseconds)
        {
            string result;
            try
            {
                if (diffMiliseconds != null && diffMiliseconds != 0)
                {
                    var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = new PersianDateTimeHelper(dateTime).ToString("yyyy/MM/dd HH:mm:ss.fff");
                }
                else
                    result = null;
            }
            catch (Exception)
            {
                result = null;
            }
            return result;
        }
    }
}
