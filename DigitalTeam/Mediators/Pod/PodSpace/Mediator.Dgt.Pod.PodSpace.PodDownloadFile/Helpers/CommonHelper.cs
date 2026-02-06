using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

    }
}
