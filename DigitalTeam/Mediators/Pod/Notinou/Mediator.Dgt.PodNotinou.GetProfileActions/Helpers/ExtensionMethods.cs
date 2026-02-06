using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;

namespace Mediator.Dgt.PodNotinou.GetProfileActions.Helpers
{
    public static class ExtensionMethods
    {
        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds, ILogger logger)
        {
            string result = string.Empty;
            try
            {
                if (!(diffMiliseconds == null || diffMiliseconds == 0))
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = dateTime.ToString("yyyy/MM/dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                }
                else                
                    result = null;
                
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_ToSafeStringDateTimeWithoutDefault", ex);
                result = null;
            }

            return result;
        }
    }
}
