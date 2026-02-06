using System.Collections.Generic;
namespace Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }
    }
}
