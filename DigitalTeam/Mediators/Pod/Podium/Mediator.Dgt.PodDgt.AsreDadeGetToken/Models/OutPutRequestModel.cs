using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.AsreDadeGetToken.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> CreateRequest(KeyValuePair<string, string> scProductId, KeyValuePair<string, string> scApiKey)
        {
            var outputParams = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(scProductId.Key, scProductId.Value),
                new KeyValuePair<string, string>(scApiKey.Key, scApiKey.Value)
            };

            return outputParams;
        }
    }
}