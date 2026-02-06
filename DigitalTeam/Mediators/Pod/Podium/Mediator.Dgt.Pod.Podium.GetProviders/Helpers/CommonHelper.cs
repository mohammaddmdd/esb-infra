using System.Collections.Generic;
namespace Mediator.Dgt.Pod.Podium.GetProviders.Helpers
{
    public class CommonHelper
    {
        public static List<KeyValuePair<string, string>> Set(string body , string productId, string apiKey)
        {

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", productId),
                                        new KeyValuePair<string, string>("scApiKey", apiKey),
                                        new KeyValuePair<string, string>("body", body),
                                    }
                                 );
            return outputParams;
        }
    }
}
