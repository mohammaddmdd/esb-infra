using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(string body, string scProductId, string scApiKey)
        {
            var outputParams = new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", scProductId),
                                        new KeyValuePair<string, string>("scApiKey", scApiKey),
                                        new KeyValuePair<string, string>("body", body)
                                    };

            return outputParams;
        }
    }
}
