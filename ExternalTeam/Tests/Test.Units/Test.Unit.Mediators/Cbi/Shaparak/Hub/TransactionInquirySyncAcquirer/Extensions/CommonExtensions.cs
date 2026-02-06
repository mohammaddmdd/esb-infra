using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Extensions
{
    public static class CommonExtensions
    {
        public static string ToSafeDateTime(this string input)
        {
            string result;
            try
            {
                if (input != null && input != "0")
                {
                    var milliseconds = input.ToSafeLong();
                    if (milliseconds == 0)
                        return null;

                    var dateTime = new DateTime(1970, 1, 1).AddMilliseconds(milliseconds).ToLocalTime();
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
