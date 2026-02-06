using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Helpers
{

    public static class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }
        public static void CheckNotNull(Dictionary<string, string> dictionary, string property, string[] data)
        {
            if (data != null && data.Any() && !Array.Exists(data, c => c == ""))
            {
                dictionary.Add($"{property}", string.Join($"&{property}=", data));
            }
        }
    }

}
