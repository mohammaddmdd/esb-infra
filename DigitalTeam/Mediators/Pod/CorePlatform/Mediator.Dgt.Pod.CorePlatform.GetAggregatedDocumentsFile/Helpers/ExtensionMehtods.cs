using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Text.RegularExpressions;

namespace Mediator.Dgt.Pod.CorePlatform.GetAggregatedDocumentsFile.Helpers
{
    internal static class ExtensionMehtods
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
    }
}