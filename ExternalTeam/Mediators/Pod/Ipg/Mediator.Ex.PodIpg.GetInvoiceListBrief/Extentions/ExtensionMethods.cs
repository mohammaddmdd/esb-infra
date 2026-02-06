using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Extentions
{
    public static class ExtensionMethods
    {
        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds)
        {
            var result = string.Empty;

            try
            {
                if (!(diffMiliseconds == null || diffMiliseconds == 0))
                {
                    var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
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
            }
            return result;
        }
    }
}
