using System.Collections.Generic;
using System.Linq;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Helpers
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
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, List<string> data)
        {
            if ((data != null && data.Any()))
            {
                dictionary.Add(propertyName, string.Join($"&{propertyName}=", data));
            }
        }
    }
}
