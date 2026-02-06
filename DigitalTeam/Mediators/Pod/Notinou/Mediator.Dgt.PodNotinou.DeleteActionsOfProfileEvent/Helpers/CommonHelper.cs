using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.DeleteActionsOfProfileEvent.Helpers
{
    internal class CommonHelper
    {

        public static void AddOnNotNullOrWhiteSpace(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }
    }
}
