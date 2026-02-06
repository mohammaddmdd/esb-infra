using System;
using System.Globalization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Helpers
{
    internal static class ExtensionMethods
    {
        public static string ConvertPersianToGregorianDate(this string inputDate, string inputDateFormat, string outputDateFormat, ILogger logger)
        {
            string result = null;
            try
            {
                DateTime? parsedDate = DateTime.TryParseExact(inputDate, inputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

                if (parsedDate != null)
                    result = new DateTime(parsedDate.Value.Year, parsedDate.Value.Month, parsedDate.Value.Day, new PersianCalendar())
                          .ToString(outputDateFormat);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_ConvertPersianToGregorianDate", ex);
            }

            return result;
        }
    }
}