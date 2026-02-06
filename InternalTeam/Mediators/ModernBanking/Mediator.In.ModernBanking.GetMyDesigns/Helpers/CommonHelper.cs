
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetMyDesigns.Helpers
{
    internal class CommonHelper
    {
        public static void AddIfNotNull(DispatcherMessage dispatcherMessage, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dispatcherMessage.EndPointModel.QueryStrings.Add(propertyName, data);
        }

        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString() };
        }

        public static string ConvertToSpecialCharachters(string input)
        {
            if (string.IsNullOrEmpty(input)) return null;
            return input.Replace(":", "%3A").Replace("+", "%2B");
        }
    }
}
