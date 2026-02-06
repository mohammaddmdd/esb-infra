using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
    }
}