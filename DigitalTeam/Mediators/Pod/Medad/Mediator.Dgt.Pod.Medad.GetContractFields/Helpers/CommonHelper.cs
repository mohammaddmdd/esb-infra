using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.GetContractFields.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToSafeString());
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToSafeString());
        }
    }
}