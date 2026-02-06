using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Helpers
{
    public static class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string data, string propertyName)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }
    }
}
