using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GasBillInquiry.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> CreateRequest(string Key, string productId, string apiKey, string responseType)
        {
            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("key", Key),
                                        new KeyValuePair<string, string>("scProductId", productId),
                                        new KeyValuePair<string, string>("scApiKey", apiKey),
                                        new KeyValuePair<string, string>("responseType", responseType)
                                    });
            return outputParams;
        }
    }
}
