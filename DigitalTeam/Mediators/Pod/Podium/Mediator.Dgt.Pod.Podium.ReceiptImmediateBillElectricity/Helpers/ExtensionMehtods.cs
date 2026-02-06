using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Helpers
{
    internal static class ExtensionMethods
    {

        public static DateTime? ConvertPersianToGregorianDate(this string inputDate, string inputDateFormat, ILogger logger)
        {
            DateTime? result = null;
            try
            {
                DateTime? parsedDate = DateTime.TryParseExact(inputDate, inputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

                if (parsedDate != null)
                    result = new DateTime(parsedDate.Value.Year, parsedDate.Value.Month, parsedDate.Value.Day, parsedDate.Value.Hour, parsedDate.Value.Minute, parsedDate.Value.Second, new PersianCalendar());
            }
            catch (Exception ex)
            {
                result = null;
                logger.MediatorInFlowCatch("Error_ConvertPersianToGregorianDate", ex);
            }

            return result;
        }
    }
    
}
