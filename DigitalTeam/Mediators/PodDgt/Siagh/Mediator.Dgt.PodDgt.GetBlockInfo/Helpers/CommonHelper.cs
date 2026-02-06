using System.Collections.Generic;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Helpers
{
    public class CommonHelper
    {
        public static void CheckNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
            {
                dictionary.Add(propertyName, data);
            }
        }
    }
}
