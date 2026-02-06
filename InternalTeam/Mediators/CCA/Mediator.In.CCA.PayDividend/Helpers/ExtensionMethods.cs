using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.In.CCA.PayDividend.Helpers
{
    public static class ExtensionMethods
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

        public static string SignSHA1(this string dataToSign, string privateKey, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(privateKey))
                return null;

            string result = null;
            try
            {
                RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
                rSACryptoServiceProvider.FromXmlString(privateKey);

                byte[] signed = rSACryptoServiceProvider.SignData(Encoding.UTF8.GetBytes(dataToSign), SHA1.Create());
                result = Convert.ToBase64String(signed);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Exception_SignSHA1", ex);
            }

            return result;
        }

        public static bool IsExceded(this int size, int maxLimit) => size > maxLimit;
    }
}