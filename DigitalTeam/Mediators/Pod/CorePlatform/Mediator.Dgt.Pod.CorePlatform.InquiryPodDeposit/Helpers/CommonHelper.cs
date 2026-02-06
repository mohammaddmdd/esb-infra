using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Helpers
{
    public static class CommonHelper
    {
        public static bool IsNullOrWhiteSpace(string data)
        {
            return string.IsNullOrWhiteSpace(data);
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }
    }
}
