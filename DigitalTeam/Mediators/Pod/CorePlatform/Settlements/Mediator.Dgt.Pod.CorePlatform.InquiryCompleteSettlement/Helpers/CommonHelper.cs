using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Helpers
{
    public static class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, decimal? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToSafeString());
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, long? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToSafeString());
        }
    }
}