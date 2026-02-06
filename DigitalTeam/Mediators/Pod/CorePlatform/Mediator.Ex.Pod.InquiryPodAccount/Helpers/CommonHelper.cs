using System.Collections.Generic;

namespace Mediator.Ex.Pod.InquiryPodAccount.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNullOnAdd(Dictionary<string, string> dictionary, string data, string propertyName)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }

        public static void CheckPropHasValue(string input, ref int errorCount)
        {
            if (!string.IsNullOrWhiteSpace(input))
                errorCount++;
        }
    }
}
