using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.BlockAccount.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, decimal? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
    }
}
