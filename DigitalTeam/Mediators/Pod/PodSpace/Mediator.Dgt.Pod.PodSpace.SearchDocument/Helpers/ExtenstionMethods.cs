using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Helpers
{
    public static class ExtensionMethod
    {
        public static string ConvertMilliSecondToDateTimeString(this long? diffMilliSeconds, ILogger logger, string dateTimeFormat)
        {
            string result = null;
            try
            {
                if (diffMilliSeconds != null && diffMilliSeconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMilliSeconds.Value).ToLocalTime();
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