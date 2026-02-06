using Microsoft.Extensions.Logging;
using System;
using System.Globalization;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Helpers
{
    public static class CommonHelper
    {
        public static string ToDateTimeWithFormat(this string input, string format, string newFormat, ILogger logger)
        {
            try
            {
                return DateTime.ParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None).ToString(newFormat);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, ex.Message);
            }
            return null;
        }
    }
}
