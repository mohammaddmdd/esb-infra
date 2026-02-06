using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Helpers
{
    public static class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, int? data, string propertyName)
        {
            if (data != null)
            {
                dictionary.Add(propertyName, data.ToString());
            }
        }
        public static void CheckNotNull(Dictionary<string, string> dictionary, string data, string propertyName)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }
       
        public static void CheckNotNull(Dictionary<string, string> dictionary, bool? data, string propertyName)
        {
            if (data != null)
            {
                dictionary.Add(propertyName, data.ToString());
            }
        }
        
    }
}
