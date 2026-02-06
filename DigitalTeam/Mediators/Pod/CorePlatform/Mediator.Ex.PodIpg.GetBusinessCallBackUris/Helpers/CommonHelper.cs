using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Helpers
{
    public static class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string data, string propertyName)
        {
            if (!string.IsNullOrEmpty(data))            
                dictionary.Add(propertyName, data);          
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, bool? data, string propertyName)
        {
            if (data != null)            
                dictionary.Add(propertyName, data.ToString());          
        }
    }
}
