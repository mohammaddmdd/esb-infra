using System;
using System.Globalization;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers
{
    public static class ExtensionMethods
    {

        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds)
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
                {
                    result = null;
                }
            }
            catch (Exception ex)
            {
                result = null;
                //logger.MediatorOutFlowCatch(ex.Message, ex);
            }
            return result;

        }
        public static DateTime? ToSafeDateTime(this long? diffMiliseconds)
        {
            DateTime? result = null;
            try
            {   
                if (!(diffMiliseconds == null || diffMiliseconds == 0))
                {
                    DateTime resultDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    resultDateTime = resultDateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = resultDateTime;
                }
                else
                {
                    result = null;
                }
            }
            catch (Exception ex)
            {
                result = null;
                //logger.MediatorOutFlowCatch(ex.Message, ex);
            }

            return result;

        }
    }
}