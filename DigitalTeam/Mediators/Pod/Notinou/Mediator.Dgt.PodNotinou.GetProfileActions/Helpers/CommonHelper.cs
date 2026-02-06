using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetProfileActions.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string data, string propertyName)
        {
            if (!string.IsNullOrWhiteSpace(data))            
                dictionary.Add(propertyName, data);            
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, bool? data, string propertyName)
        {
            if (data != null)            
                dictionary.Add(propertyName, data.ToString());           
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, long? data, string propertyName)
        {
            if (data != null)            
                dictionary.Add(propertyName, data.ToString());            
        }
    }
}
