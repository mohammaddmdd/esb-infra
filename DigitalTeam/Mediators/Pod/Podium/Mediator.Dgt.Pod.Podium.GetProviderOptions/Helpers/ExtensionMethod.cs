using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Helpers
{
    public static class ExtensionMethod
    {
        public static string ConvertSecondToDateTimeString(this long? diffSeconds, ILogger logger, string dateTimeFormat)
        {
            string result = null;
            try
            {
                if (diffSeconds != null && diffSeconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddSeconds(diffSeconds.Value).ToLocalTime();
                    result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
                }
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorOutFlowCatch("Error_ConvertSecondToDateTimeString", ex);
            }
            return result;
        }
    }
}
