using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }
    }
}