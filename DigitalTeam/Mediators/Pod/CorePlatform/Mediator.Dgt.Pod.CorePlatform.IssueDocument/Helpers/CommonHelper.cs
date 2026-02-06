using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.IssueDocument.Helpers
{
    public static class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, long? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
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
