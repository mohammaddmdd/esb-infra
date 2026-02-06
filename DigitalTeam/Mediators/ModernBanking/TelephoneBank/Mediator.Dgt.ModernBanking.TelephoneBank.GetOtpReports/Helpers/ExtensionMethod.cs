using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Helpers
{
    public static class ExtensionMethod
    {
        public static bool IsExceded(this int? size, int maxLimit) => size.ToSafeInt() > maxLimit;

        public static string ReplaceRegex(this string date, string oldString, string newString, ILogger logger)
        {
            try
            {
                if (date != null)
                {
                    Regex regex = new Regex(oldString);
                    date = regex.Replace(date, newString);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_ReplaceRegex", ex);
            }

            return date;
        }
    }
}