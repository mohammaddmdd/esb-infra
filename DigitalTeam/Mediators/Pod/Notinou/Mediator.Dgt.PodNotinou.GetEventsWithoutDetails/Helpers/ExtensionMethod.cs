using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Globalization;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Helpers
{
    public static class ExtensionMethod
    {
        public static string ConvertMillisecondToDateTimeString(this long? diffMilliseconds, string dateTimeFormat, ILogger logger)
        {
            string result = null;
            try
            {
                if (diffMilliseconds != null && diffMilliseconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMilliseconds.Value).ToLocalTime();
                    result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
                }
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorOutFlowCatch("Error_ConvertMillisecondToDateTimeString", ex);
            }

            return result;
        }

        public static bool IsExceded(this int? size, int maxSize) => size.ToSafeInt() > maxSize;

    }
}
