using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.ShortLink.Helpers
{
    public class CommonHelper
    {

        public static void CheckNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void CheckNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, long? data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data.ToSafeString()));
        }

    }
}
