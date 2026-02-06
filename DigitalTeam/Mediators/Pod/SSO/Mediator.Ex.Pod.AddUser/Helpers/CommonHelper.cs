using System.Collections.Generic;

namespace Mediator.Ex.Pod.AddUser.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }
    }
}