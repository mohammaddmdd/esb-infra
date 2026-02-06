using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Text.RegularExpressions;

namespace Mediator.In.Core.IssuableChequeIssuance.Helpers
{
    public static class ExtenstionMethods
    {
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

        internal static void AddOnNotNullWithStringComparison(this Dictionary<string, string> dictionary, string key, string value, StringComparison comparison)
        {
            var removeItem = dictionary.Keys.FirstOrDefault(k => string.Equals(k, key, comparison));
            if (!string.IsNullOrWhiteSpace(removeItem))
                dictionary.Remove(removeItem);

            dictionary.Add(key, value);
        }
    }
}