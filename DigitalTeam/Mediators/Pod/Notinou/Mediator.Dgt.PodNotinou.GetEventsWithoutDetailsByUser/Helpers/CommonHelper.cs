using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
    }
}