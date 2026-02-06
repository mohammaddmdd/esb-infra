using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.EditCalendar.Helpers
{
    internal class CommonHelper
    {
        public static void AddNoneNullData(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void AddNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, long? data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data.ToSafeString()));
        }

        public static void AddNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, List<long> data)
        {
            if (data != null && data.Any())
                foreach (var item in data)
                    AddNotNull(dictionary, propertyName, item);
        }
    }
}
