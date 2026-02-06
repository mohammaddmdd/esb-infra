using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.EditTagCalendar.Helpers
{
    internal class CommonHelper
    {
        public static void AddNoneNullData(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }
    }
}