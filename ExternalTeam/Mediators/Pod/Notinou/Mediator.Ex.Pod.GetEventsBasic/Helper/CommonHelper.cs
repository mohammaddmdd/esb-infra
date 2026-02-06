using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.GetEventsBasic.Helper
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string data, string propertyName)
        {
            if (!string.IsNullOrWhiteSpace(data))            
                dictionary.Add(propertyName, data);            
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, long? data, string propertyName)
        {
            if (data!=null)
                dictionary.Add(propertyName, data.ToSafeString());
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, bool? data, string propertyName)
        {
            if (data != null)            
                dictionary.Add(propertyName, data.ToString());            
        }

        public static void CheckNotNull(Dictionary<string, string> dictionary, int? data, string propertyName)
        {
            if (data != null)            
               dictionary.Add(propertyName, data.ToString());            
        }
    }
}
