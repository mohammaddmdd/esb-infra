using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, List<string> data)
        {
            if (data != null && data.Any())
                dictionary.Add(propertyName, string.Join($"&{propertyName}=", data));
        }
    }
}