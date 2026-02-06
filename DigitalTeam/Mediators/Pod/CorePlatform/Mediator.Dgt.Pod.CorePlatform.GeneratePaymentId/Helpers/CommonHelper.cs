using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }
    }
}
