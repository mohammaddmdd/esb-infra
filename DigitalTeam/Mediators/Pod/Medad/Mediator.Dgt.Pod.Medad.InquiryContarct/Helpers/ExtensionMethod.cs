using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Mediator.Dgt.Pod.Medad.InquiryContract.Helpers
{
    internal static class ExtensionMethod
    {
        public static DateTime? ConvertPDateToGregorianDate(this string shamsiDate, ILogger logger)
        {
            DateTime? dateTime = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(shamsiDate))
                {
                    var splitedShamsiDate = shamsiDate.Split('/');
                    PersianCalendar persianCalendar = new PersianCalendar();
                    dateTime = new DateTime(splitedShamsiDate[0].ToSafeInt(), splitedShamsiDate[1].ToSafeInt(), splitedShamsiDate[2].ToSafeInt(), persianCalendar);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_ConvertPDateToGregorianDate", ex);
            }

            return dateTime;
        }

        public static long? ConvertDateTimeToMilliseconds(this DateTime? gregorianDate, ILogger logger)
        {
            long? totalMillisecond = null;
            try
            {
                if (gregorianDate != null)
                {
                    var epochTime = DateTime.Parse("1970-01-01 00:00:00.000");
                    totalMillisecond = (long)gregorianDate.Value.Subtract(epochTime).TotalMilliseconds;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_ConvertDateTimeToMilliseconds", ex);
            }


            return totalMillisecond;
        }

        public static string CreateErrorMessage(this List<string> message)
        {
            StringBuilder result = new StringBuilder();

            if (message?.Count() == 1)
                result = result.Append(message.FirstOrDefault().ToSafeString());
            else
            {
                int index = 1;
                message?.ForEach(x => result.Append(string.Concat(index++, "- ", x.ToSafeString(), Environment.NewLine)));
            }

            return result.ToSafeString();
        }
    }
}
