using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;

namespace Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Helpers
{
    public static class ExtenstionMethods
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
                    result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_ConvertMillisecondToDateTimeString", ex);
            }

            return result;
        }
    }
}
