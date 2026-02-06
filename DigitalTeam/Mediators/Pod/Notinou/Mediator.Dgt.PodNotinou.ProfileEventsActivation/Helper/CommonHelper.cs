using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.ProfileEventsActivation.Helper
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, long? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
    }
}
