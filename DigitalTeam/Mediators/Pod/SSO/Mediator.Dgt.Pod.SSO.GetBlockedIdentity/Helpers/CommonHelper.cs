using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }
    }
}