using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;

namespace Mediator.Dgt.Pod.PodSpace.ShortLink.Helpers
{
    public static class ExtensionMethod
    {
        public static string ConvertMiliSecondToDateTimeString(this long? diffMiliSeconds, ILogger logger, string dateTimeFormat)
        {
            string result = null;
            try
            {
                if (diffMiliSeconds != null && diffMiliSeconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMiliSeconds.Value).ToLocalTime();
                    result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
                }
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorOutFlowCatch("Error_ConvertMiliSecondToDateTimeString", ex);
            }
            return result;
        }
    }
}
