using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, List<string> data)
        {
            if ((data?.Any()).GetValueOrDefault(false))
                dictionary.Add(propertyName, string.Join($"&{propertyName}=", data));
        }
    }
}