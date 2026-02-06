using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }
    }
}
