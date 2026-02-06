using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.CreateTagCalendar.Helpers
{
    internal class CommonHelper
    {
        public static void AddNonNullData(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }
    }
}