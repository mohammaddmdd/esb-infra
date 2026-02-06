using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.ResetUserPassword.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void AddOnNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data.ToSafeString()));
        }
    }
}