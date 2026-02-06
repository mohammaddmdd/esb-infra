using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.FaceVerification.Helpers
{
    internal class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }
    }
}