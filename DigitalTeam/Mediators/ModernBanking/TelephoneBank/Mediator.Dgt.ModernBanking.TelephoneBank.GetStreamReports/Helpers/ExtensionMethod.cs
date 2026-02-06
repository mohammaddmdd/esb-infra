using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Helpers
{
    public static class ExtensionMethod
    {
        public static bool IsExceded(this int? limit, int maxLimit) => limit.ToSafeInt() > maxLimit;

        public static string ReplaceRegex(this string data, string oldString, string newString, ILogger logger)
        {
            try
            {
                if (data != null)
                {
                    Regex regex = new Regex(oldString);
                    data = regex.Replace(data, newString);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Error_ReplaceRegex", ex);
            }

            return data;
        }
    }
}