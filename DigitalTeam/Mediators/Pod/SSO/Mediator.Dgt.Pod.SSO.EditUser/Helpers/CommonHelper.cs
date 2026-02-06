using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.EditUser.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void AddOnTrue(List<KeyValuePair<string, string>> dictionary, string propertyName, bool data)
        {
            if (data)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data.ToString()));
        }
    }
}