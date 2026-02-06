using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.Bi.CalculateCustomerScore.Helpers
{
    public static class ExtensionMethod
    {
        public static string ReplaceRegex(this string data, string oldString, string newString, ILogger logger)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(data))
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