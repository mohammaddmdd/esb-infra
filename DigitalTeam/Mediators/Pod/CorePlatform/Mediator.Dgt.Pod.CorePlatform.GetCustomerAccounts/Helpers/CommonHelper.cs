using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetCustomerAccounts.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }

        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
            {
                dictionary.Add(propertyName, data.ToSafeString());
            }
        }
    }
}
