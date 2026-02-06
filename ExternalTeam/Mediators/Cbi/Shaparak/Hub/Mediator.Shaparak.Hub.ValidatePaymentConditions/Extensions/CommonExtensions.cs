using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
namespace Mediator.Shaparak.Hub.ValidatePaymentConditions.Extensions
{
    public static class CommonExtensions
    {
        public static string ToSafeDateTime(this long? registrationDate)
        {
            string result;
            try
            {
                if (registrationDate != null && registrationDate != 0)
                {
                    var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(registrationDate.Value).ToLocalTime();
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
