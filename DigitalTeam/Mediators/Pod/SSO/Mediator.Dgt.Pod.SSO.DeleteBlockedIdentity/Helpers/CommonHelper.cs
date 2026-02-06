using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.DeleteBlockedIdentity.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }
    }
}