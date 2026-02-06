using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Helpers
{
    public static class HeadersHelper
    {


        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            var header = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(header))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[header] = new string[] { headerValue };
        }

        //private static readonly Regex HeaderNameRegex = new Regex(@"^[A-Za-z0-9\-]+$", RegexOptions.Compiled);
        //private static readonly Regex HeaderValueRegex = new Regex("^[\x20-\x7E]+$", RegexOptions.Compiled); // printable ASCII

        ///// <summary>
        ///// Adds required headers to the DispatcherMessage for external service calls.
        ///// Validates header names and values for allowed characters.
        ///// Logs validation failures before throwing ArgumentException.
        ///// </summary>
        ///// <param name="dispatcherMessage">The dispatcher message to add headers to.</param>
        ///// <param name="keyValues">Dictionary of header key-value pairs.</param>
        ///// <param name="logger">Optional logger for validation failures.</param>
        //public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues, ILogger logger = null)
        //{
        //    foreach (var obj in keyValues)
        //    {
        //        if (!IsValidHeaderName(obj.Key))
        //        {
        //            logger?.LogError($"Invalid header name: {obj.Key}");
        //            throw new ArgumentException($"Invalid header name: {obj.Key}");
        //        }
        //        if (!IsValidHeaderValue(obj.Value))
        //        {
        //            logger?.LogError($"Invalid header value for '{obj.Key}': {obj.Value}");
        //            throw new ArgumentException($"Invalid header value for '{obj.Key}': {obj.Value}");
        //        }
        //        AddHeader(dispatcherMessage, obj.Key, obj.Value);
        //    }
        //}


        //private static bool IsValidHeaderName(string headerName)
        //{
        //    return !string.IsNullOrWhiteSpace(headerName) && HeaderNameRegex.IsMatch(headerName);
        //}

        //private static bool IsValidHeaderValue(string headerValue)
        //{
        //    return headerValue != null && HeaderValueRegex.IsMatch(headerValue);
        //}
    }
}
