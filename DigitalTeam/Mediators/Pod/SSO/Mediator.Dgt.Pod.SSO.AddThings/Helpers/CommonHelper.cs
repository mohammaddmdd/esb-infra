using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.AddThings.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void AddOnNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, List<string> data)
        {
            if (data != null && data.Any())
                foreach (var item in data)
                    if (!string.IsNullOrWhiteSpace(item))
                        dictionary.Add(new KeyValuePair<string, string>(propertyName, string.Join(",", item)));
        }

        public static void AddOnNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data.ToSafeString()));
        }
    }
}