using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }
    }
}
