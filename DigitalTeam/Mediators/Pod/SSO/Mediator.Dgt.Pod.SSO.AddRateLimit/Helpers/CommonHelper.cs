using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AddRateLimit.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void AddOnNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data.ToString()));
        }
    }
}