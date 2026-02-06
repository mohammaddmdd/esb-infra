using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.PodUploadFile.Helpers
{
    public static class CommonHelper
    {
        public static DateTime? GetLocalTimeFromUtcByMilliSec(this long inputMilliseconds)
        {
            return (new DateTime(1970, 1, 1)).AddMilliseconds(inputMilliseconds).ToLocalTime();
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, List<string> datas)
        {
            dictionary.Add(propertyName, String.Join($"&{propertyName}=", datas));
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToSafeString());
        }
    }
}
