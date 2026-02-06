
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetMyInstances.Helpers
{
    public static class CommonHelper
    {
        public static void AddIfNotNull(this Dictionary<string, string> queryString, string propertyName, string data = null, List<int> statuses = null)
        {
            if (!string.IsNullOrEmpty(data) && data.Any())
            {
                queryString.Add(propertyName, data);
            }
            if (statuses != null && statuses.Any())
            {
                string status = "";
                foreach (var item in statuses)
                {
                    status += "input.status="+$"{item}&";
                }
                if(!string.IsNullOrEmpty(status))
                    status = status.Substring(0,status.Length - 1);
                queryString["input.pageNumber"] = queryString["input.pageNumber"] + $@"&{status}";
            }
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
