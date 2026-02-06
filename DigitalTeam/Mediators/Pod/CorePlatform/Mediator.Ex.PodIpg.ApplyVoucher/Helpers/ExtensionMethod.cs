using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Helpers
{
    public static class ExtensionMethod
    {
        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds, ILogger logger)
        {
            string result = null;
            try
            {
                if (diffMiliseconds != null && diffMiliseconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = dateTime.ToString("yyyy/MM/dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                }
                else
                {
                    result = null;
                }
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorOutFlowCatch("Error_ToSafeStringDateTimeWithoutDefault", ex);
            }
            return result;

        }
    }
}
