using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, List<string> data)
        {
            dictionary.Add(propertyName, string.Join($"&{propertyName}=", data));
        }
    }
}