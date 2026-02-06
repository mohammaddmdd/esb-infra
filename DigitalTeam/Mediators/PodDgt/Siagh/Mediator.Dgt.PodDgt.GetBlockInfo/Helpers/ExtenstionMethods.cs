using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;
using System.Text.RegularExpressions;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Helpers
{
    public static class ExtenstionMethods
    {
        public static string RemoveIBansIR(this string sheba ,ILogger logger)
        {
            try
            {
                Regex regex = new Regex("[i-i r-r I-I R-R]");
                sheba = regex.Replace(sheba, "");
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_RemoveIBansIR", ex);
            }
            return sheba;
        }
        public static string ConvertPersianDateTimeFormat(this string peresianDateTime,string newFormat, ILogger logger)
        {
            string result = string.Empty;
            try
            {
                PersianDateTimeHelper.TryParse(peresianDateTime, out var outPersianDateTime);
                result = outPersianDateTime.ToString(newFormat);
            }
            catch (Exception ex)
            {
                result = peresianDateTime;
                logger.MediatorInFlowCatch("ConvertPersianDateTimeFormat", ex);
            }
            return result;
        }

        public static string ToSafeStringDateTimeWithoutDefault(this long? diffMiliseconds, ILogger logger,string dateTimeFormat)
        {
            string result = null;
            try
            {
                if (diffMiliseconds != null && diffMiliseconds != 0)
                {
                    DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    dateTime = dateTime.AddMilliseconds(diffMiliseconds.Value).ToLocalTime();
                    result = dateTime.ToString(dateTimeFormat, CultureInfo.InvariantCulture);//"yyyy/MM/dd HH:mm:ss.fff"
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
