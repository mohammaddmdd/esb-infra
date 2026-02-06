using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodAccountBalance.Helper
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string data, string propertyName)
        {
            if (!string.IsNullOrWhiteSpace(data))
            {
                dictionary.Add(propertyName, data);
            }
        }
    }
}
